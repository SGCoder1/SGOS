namespace SGOS_G3.GUI
{
    internal abstract class ClippableGraphicalObject : GraphicalObject
    {
        internal abstract void ClipUp(int pixels);

        internal abstract void ClipDown(int pixels);

        internal abstract void ResetClip();
    }
}
