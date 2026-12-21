using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System.Diagnostics;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.FileSystem.Fat;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Storage;
using SGOS_G3.GUI;
using Sys = Cosmos.Kernel.System;

namespace SGOS_G3.Setup
{
    internal class SetupIntro
    {
        internal static void Execute()
        {
            for (int i = 0; i < VfsManager.Mounts.Count; i++)
            {
                var tmpMount = VfsManager.Mounts[i];
                Log.WriteString($"[SGOS_SETUP] {tmpMount.Name} in {tmpMount.MountPoint} @ {tmpMount.Source}\n");
            }

            //
            // Page 1
            //

            DOSCanvas setupCanvas = new(Canvas.GetFullScreen()) { Background = ConsoleColor.DarkCyan };
            setupCanvas.Draw(10, 2, "Welcome to SGOS!");
            setupCanvas.Draw(10, 3, "This will take you through the setup of the OS.");
            setupCanvas.SetBind(0, ConsoleKey.Enter, "Next");
            setupCanvas.WriteFooter();

            while (Console.ReadKey(true).Key != ConsoleKey.Enter)
            {
            }

            //
            // Page 2
            //

            setupCanvas.Clear();
            setupCanvas.Draw(10, 2, "Please wait");

            List<Partition> partitionsToDisplay = GetDisplayablePartitions();
            if (partitionsToDisplay.Count == 0)
            {
                IBlockDevice? rawDisk = StorageManager.PrimaryDevice;
                if (rawDisk is null)
                {
                    setupCanvas.Clear();
                    setupCanvas.Draw(10, 2, "An error occurred during setup.");
                    setupCanvas.Draw(10, 4, "There are no available partitions to install on.");
                    setupCanvas.Draw(10, 5, "Press any key to continue.");

                    Console.Read();
                    return;
                }

                // If either partition recorder exists, just create a partition

            RECORD_CHECK:
                if (Gpt.IsGpt(rawDisk) || Mbr.IsMbr(rawDisk))
                {
                    Log.WriteString("[SGOS] The disk has a record. Creating one now.\n");
                    if (!PartitionManager.Create(rawDisk, 128, 131072, 0x0C, Gpt.BasicDataPartitionType))
                    {
                        setupCanvas.Clear();
                        setupCanvas.Draw(10, 2, "An error occurred during setup.");
                        setupCanvas.Draw(10, 4, "Setup was unable to create a partition.");
                        setupCanvas.Draw(10, 5, "Press any key to continue.");

                        Console.Read();
                        return;
                    }

                    StorageManager.RescanPartitions(rawDisk);
                    partitionsToDisplay = GetDisplayablePartitions();
                    goto ST_PAGE_3;
                }

                Log.WriteString("[SGOS] The disk did not have a record. Creating one now.\n");
                Gpt.Create(rawDisk);
                goto RECORD_CHECK;
            }

            //
            // Page 3
            //

        ST_PAGE_3:
            setupCanvas.Clear();
            setupCanvas.ClearBind(-1);
            setupCanvas.SetBind(0, ConsoleKey.UpArrow, "Scroll Up");
            setupCanvas.SetBind(1, ConsoleKey.DownArrow, "Scroll Down");
            setupCanvas.SetBind(2, ConsoleKey.Enter, "Accept");

            FatFileSystemType fat = new();
            if (!VfsManager.RegisterFileSystem(Constants.DefaultFATDriver, fat))
            {
                setupCanvas.Clear();
                setupCanvas.Draw(10, 3, "The partition already has a file system and is unable to create one.");
                return;
            }

            OptionMenu menu = new(setupCanvas) { Prompt = "Select the partition to install on.", IncludeFooter = true };
            for (int i = 0; i < partitionsToDisplay.Count; i++)
            {
                if (i == 4) // partition limit reached, no page support
                {
                    break;
                }

                ulong bytes = GetPartitionBytes(partitionsToDisplay[i]);
                menu.AddOption($"{partitionsToDisplay[i].Name} ({bytes / 1024} KB)");
            }

            setupCanvas.Clear();
            setupCanvas.WriteFooter();
            int responseIndex = menu.EvaluateOption();

            setupCanvas.Clear();
            setupCanvas.Draw(10, 3, "This setup will now restart to save changes and begin");
            setupCanvas.Draw(10, 4, "installation. Press [Enter] to continue.");

            while (Console.ReadKey(true).Key != ConsoleKey.Enter)
            {
            }

            Partition selectedPartition = partitionsToDisplay[responseIndex];
            if (selectedPartition is null)
            {
                setupCanvas.Clear();
                setupCanvas.Draw(10, 3, "An internal error occured when selecting the partition.");
                setupCanvas.Draw(10, 4, "Press any key to continue.");
                goto FAIL;                
            }
            
            Log.WriteString($"[SGOS_SETUP] Selected Partition: {selectedPartition.Name}\n");
            Log.WriteString($"[SGOS_SETUP] Partition Start: {selectedPartition.StartSector}\n");
            Log.WriteString($"[SGOS_SETUP] Partition Block Length: {selectedPartition.BlockCount}\n");
            Log.WriteString($"[SGOS_SETUP] Partition Block Size: {selectedPartition.BlockSize}\n");
            Log.WriteString($"[SGOS_SETUP] Partition Host Name: {selectedPartition.Host.Name}\n");

            if (!VfsManager.TryFormat(Constants.DefaultFATDriver, selectedPartition, new FatFormatOptions() { Type = FatType.Fat32, VolumeLabel = "COSMOS     " }))
            {
                setupCanvas.Clear();
                setupCanvas.Draw(10, 3, "Failed to format partition. Press any key to continue.");
                goto FAIL;
            }

            if (!VfsManager.TryMount(Constants.DefaultFATDriver, selectedPartition, MountFlags.None, "/0", out var mount))
            {
                setupCanvas.Clear();
                setupCanvas.Draw(10, 3, "Failed to mount partition. Press any key to continue.");
                goto FAIL;
            }

            setupCanvas.Clear();
            setupCanvas.Draw(10, 3, "Please wait");

            Directory.CreateDirectory("/0/CoreSys");
            File.Create("/0/CoreSys/constr.sglib");
            File.Create("/0/CoreSys/devc.sglib");
            File.Create("/0/CoreSys/grph32.sglib");

            using (BinaryWriter writer = new(File.Create("/0/CoreSys/00.dat")))
            {
                writer.Write(Constants.CompressedDataHeader);
                writer.Seek(16, SeekOrigin.Begin);
                writer.Write((ulong)1);
                writer.Write((ulong)0);
                writer.Write((ulong)0);
                writer.Write((ulong)0);
            }

            setupCanvas.Clear();
            setupCanvas.Draw(10, 3, "The system will now restart to begin installation.");
            setupCanvas.Draw(10, 4, "Press any key to continue.");

            Console.ReadKey(true);
            Sys.Power.Reboot();

        FAIL:
            Console.ReadKey();
            return;
        }

        private static List<Partition> GetDisplayablePartitions()
        {
            List<Partition> result = [];
            var partitions = StorageManager.Partitions;
            for (int i = 0; i < partitions.Count; i++)
            {
                Partition p = partitions[i];
                if (p.BlockCount == 0)
                {
                    continue;
                }

                result.Add(p);
            }

            return result;
        }

        private static ulong GetPartitionBytes(Partition partition) => partition.BlockSize * partition.BlockCount;
    }
}
