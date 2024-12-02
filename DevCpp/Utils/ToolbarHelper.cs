using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DevCpp.Utils {
	internal class ToolbarHelper {

        internal static void ShowTooltips(ToolbarCollectionHelper toolbars, bool showTooltips, bool showShortcutKeys) {
            foreach (var entry in toolbars) {
                ToolStrip toolStrip = entry.Key;
                toolStrip.ShowItemToolTips = showTooltips;
                if (showTooltips == true) {
                    foreach (var child in entry.Value) {
                        ToolStripButton toolStripButton = child.Key;
                        toolStripButton.ToolTipText = ExtractTooltipFromMenu(child.Value, showShortcutKeys);
                    }
                }
            }
        }

        internal static void ShowShortcutKeysOnTooltips(List<ToolStrip> toolbars, bool enabled) {
            foreach (ToolStrip toolStrip in toolbars) {
                foreach (ToolStripButton toolStripButton in toolStrip.Items) {
                    string tooltip = toolStripButton.ToolTipText;
                    if (tooltip == null) {
                        continue;
                    }
                    //tooltip = 
                }
            }
        }

        private static string ExtractTooltipFromMenu(ToolStripMenuItem toolStrip, bool showShortcutKeys) {
            string tooltip = toolStrip.Text.Replace("&", "") + (showShortcutKeys ?
                (toolStrip.ShortcutKeys == Keys.None ? string.Empty :
                " (" + ConvertShortcutKeysToDisplayString(toolStrip.ShortcutKeys) + ")") :
                String.Empty);
            return tooltip;
        }

        private static string ConvertShortcutKeysToDisplayString(Keys shortcut) {
            if (shortcut == Keys.None) {
                return string.Empty;
            }
            return new KeysConverter().ConvertToString(shortcut);
        }
    }
}
