using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace HatidAni
{
    internal class Properties
    {
        public static ResourceLookup Resources { get; } = new ResourceLookup();

        internal class ResourceLookup
        {
            public Image? hatidani_bg
            {
                get
                {
                    string path = Path.Combine(Application.StartupPath, "hatidani_bg.png");
                    return File.Exists(path) ? Image.FromFile(path) : null;
                }
            }
        }
    }
}