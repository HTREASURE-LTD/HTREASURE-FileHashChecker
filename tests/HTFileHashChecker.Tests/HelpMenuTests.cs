using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using HTFileHashChecker.Core.Settings;
using HTFileHashChecker.UI;
using HTFileHashChecker.Windows;
using Xunit;

namespace HTFileHashChecker.Tests
{
    public class HelpMenuTests
    {
        /// <summary>HTREASURE decision, December 2026: applications no longer show the Security Advisory History window.</summary>
        [Fact]
        public void Help_menu_has_a_plain_About_item_and_no_security_advisories()
        {
            List<string> texts = null;
            Exception failure = null;
            using (var dir = new TempDir())
            {
                var thread = new Thread(() =>
                {
                    try
                    {
                        var services = AppServices.Create(typeof(MainForm).Assembly.Location, AppPaths.ForTesting(dir.Path));
                        using (var form = new MainForm(services, CommandLine.Parse(new string[0])))
                        {
                            var menu = form.MainMenuStrip ?? form.Controls.Find("", true).OfType<MenuStrip>().First();
                            var help = menu.Items.OfType<ToolStripMenuItem>().Single(i => i.Text == "&Help");
                            texts = help.DropDownItems.OfType<ToolStripMenuItem>().Select(i => i.HasDropDownItems ? i.Text + " (submenu)" : i.Text).ToList();
                        }
                    }
                    catch (Exception ex) { failure = ex; }
                });
                thread.SetApartmentState(ApartmentState.STA);
                thread.Start();
                thread.Join();
            }
            Assert.Null(failure);
            Assert.Contains("&About", texts);
            Assert.DoesNotContain(texts, t => t.IndexOf("advisor", StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }
}
