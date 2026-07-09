using System.Collections.Generic;
using DevExpress.XtraEditors;
using Scutum.Hmi.Api;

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

        public static void BindAreaLookUp(LookUpEdit lookUp, IList<AreaDto> areas)
        {
            var list = new List<AreaDto> { new AreaDto { AreaId = 0, AreaName = "全部" } };
            if (areas != null)
                list.AddRange(areas);

            lookUp.Properties.DataSource = list;
            lookUp.Properties.DisplayMember = nameof(AreaDto.AreaName);
            lookUp.Properties.ValueMember = nameof(AreaDto.AreaId);
            lookUp.Properties.NullText = string.Empty;
            lookUp.Properties.Columns.Clear();
            lookUp.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(
                nameof(AreaDto.AreaName), "车间"));
            lookUp.EditValue = 0;
        }

        public static void BindTemplateLookUp(LookUpEdit lookUp, IReadOnlyList<string> templateNames)
        {
            lookUp.Properties.DataSource = templateNames;
            lookUp.Properties.NullText = string.Empty;
            if (templateNames.Count > 0)
                lookUp.EditValue = templateNames[0];
        }
    }
}
