using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    public static class LabelLookupHelper
    {
        public static void BindStatusLookUp(LookUpEdit lookUp, IReadOnlyList<StatusOption> options)
        {
            lookUp.Properties.DataSource = options;
            lookUp.Properties.DisplayMember = nameof(StatusOption.Name);
            lookUp.Properties.ValueMember = nameof(StatusOption.Value);
            lookUp.Properties.NullText = string.Empty;
            lookUp.Properties.Columns.Clear();
            lookUp.Properties.Columns.Add(new LookUpColumnInfo(
                nameof(StatusOption.Name), "状态"));
            lookUp.EditValue = null;
        }

        public static void BindAreaLookUp(LookUpEdit lookUp, IList<AreaDto> areas, bool includeAll = true)
        {
            var list = new List<AreaDto>();
            if (includeAll)
                list.Add(new AreaDto { AreaId = 0, AreaName = "全部" });
            if (areas != null)
                list.AddRange(areas);

            lookUp.Properties.DataSource = list;
            lookUp.Properties.DisplayMember = nameof(AreaDto.AreaName);
            lookUp.Properties.ValueMember = nameof(AreaDto.AreaId);
            lookUp.Properties.NullText = string.Empty;
            lookUp.Properties.Columns.Clear();
            lookUp.Properties.Columns.Add(new LookUpColumnInfo(
                nameof(AreaDto.AreaName), "车间"));

            if (includeAll)
            {
                lookUp.EditValue = 0;
                return;
            }

            lookUp.EditValue = list.Count > 0 ? (object)list[0].AreaId : null;
        }

        public static void BindTemplateLookUp(LookUpEdit lookUp, IReadOnlyList<string> templateNames)
        {
            var list = (templateNames ?? Array.Empty<string>())
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .OrderBy(name => name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            lookUp.Properties.DisplayMember = string.Empty;
            lookUp.Properties.ValueMember = string.Empty;
            ConfigureTemplateLookUpProperties(lookUp, string.Empty, "模板");
            lookUp.Properties.DataSource = list;

            if (list.Count > 0)
                lookUp.EditValue = list[0];
            else
                lookUp.EditValue = null;
        }

        public static void BindTemplateLookUp(
            LookUpEdit lookUp,
            IList<PrintTemplateDto> templates,
            int? preferredTemplateId = null)
        {
            // 打印端按本机 CPUID 过滤白名单；标签设计列表不走此绑定
            var list = PrintTemplateAccess.FilterForCurrentClient(templates)
                .OrderBy(t => t.PrintTemplateName ?? string.Empty, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            lookUp.Properties.DisplayMember = nameof(PrintTemplateDto.PrintTemplateName);
            lookUp.Properties.ValueMember = nameof(PrintTemplateDto.PrintTemplateId);
            ConfigureTemplateLookUpProperties(
                lookUp,
                nameof(PrintTemplateDto.PrintTemplateName),
                "模板");
            lookUp.Properties.DataSource = list;

            if (list.Count == 0)
            {
                lookUp.EditValue = null;
                return;
            }

            if (preferredTemplateId.HasValue
                && list.Any(t => t.PrintTemplateId == preferredTemplateId.Value))
            {
                lookUp.EditValue = preferredTemplateId.Value;
                return;
            }

            lookUp.EditValue = list[0].PrintTemplateId;
        }

        private static void ConfigureTemplateLookUpProperties(
            LookUpEdit lookUp,
            string displayMember,
            string columnCaption)
        {
            lookUp.Properties.NullText = string.Empty;
            lookUp.Properties.TextEditStyle = TextEditStyles.Standard;
            lookUp.Properties.SearchMode = SearchMode.AutoFilter;
            lookUp.Properties.ImmediatePopup = true;
            lookUp.Properties.PopupFilterMode = PopupFilterMode.Contains;
            lookUp.Properties.AutoSearchColumnIndex = 0;
            lookUp.Properties.ShowHeader = false;
            lookUp.Properties.ShowFooter = false;
            lookUp.Properties.DropDownItemHeight = 28;
            lookUp.Properties.DropDownRows = 16;
            lookUp.Properties.BestFitMode = BestFitMode.BestFitResizePopup;
            lookUp.Properties.AllowNullInput = DefaultBoolean.True;

            lookUp.Properties.Columns.Clear();
            if (!string.IsNullOrEmpty(displayMember))
            {
                lookUp.Properties.Columns.Add(new LookUpColumnInfo(displayMember, columnCaption));
            }
            else
            {
                lookUp.Properties.Columns.Add(new LookUpColumnInfo(columnCaption));
            }
        }
    }
}
