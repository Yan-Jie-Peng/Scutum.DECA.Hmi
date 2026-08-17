using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraEditors;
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
            lookUp.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(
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
            lookUp.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(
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
            lookUp.Properties.DataSource = templateNames;
            lookUp.Properties.DisplayMember = string.Empty;
            lookUp.Properties.ValueMember = string.Empty;
            lookUp.Properties.NullText = string.Empty;
            lookUp.Properties.Columns.Clear();
            if (templateNames != null && templateNames.Count > 0)
                lookUp.EditValue = templateNames[0];
            else
                lookUp.EditValue = null;
        }

        public static void BindTemplateLookUp(
            LookUpEdit lookUp,
            IList<PrintTemplateDto> templates,
            int? preferredTemplateId = null)
        {
            // 打印端按本机 CPUID 过滤白名单；标签设计列表不走此绑定
            var list = PrintTemplateAccess.FilterForCurrentClient(templates);
            lookUp.Properties.DataSource = list;
            lookUp.Properties.DisplayMember = nameof(PrintTemplateDto.PrintTemplateName);
            lookUp.Properties.ValueMember = nameof(PrintTemplateDto.PrintTemplateId);
            lookUp.Properties.NullText = string.Empty;
            lookUp.Properties.Columns.Clear();
            lookUp.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(
                nameof(PrintTemplateDto.PrintTemplateName), "模板"));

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
    }
}
