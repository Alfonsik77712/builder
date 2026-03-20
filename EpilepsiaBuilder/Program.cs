using System;
using System.Windows.Forms;

namespace EpilepsiaBuilder
{
	// Token: 0x02000005 RID: 5
	internal static class Program
	{
		// Token: 0x06000036 RID: 54 RVA: 0x0000AD3D File Offset: 0x00008F3D
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1());
		}
	}
}
