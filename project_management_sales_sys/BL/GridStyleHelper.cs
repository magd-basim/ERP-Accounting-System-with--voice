using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;
using System.Windows.Forms;

namespace project_management_sales_sys.Helpers
{
    public static class GridStyleHelper
    {
        /// <summary>
        /// تطبيق الثيم المحاسبي الموحد ورسم 20 سطر فارغاً تلقائياً
        /// </summary>
        /// <param name="dgv">الـ DataGridView المراد تطبيق التنسيق عليه</param>
        /// <param name="targetRowCount">عدد الأسطر المطلوبة (افتراضياً 20)</param>
        public static void ApplyShamalGridStyle(DataGridView dgv, int targetRowCount = 20)
        {
            if (dgv == null) return;

            // ==========================================
            // 1. الخصائص الأساسية والألوان العامة
            // ==========================================
            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Color.FromArgb(210, 220, 230);
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;

            // ==========================================
            // 2. تنسيق رؤوس الأعمدة (Header)
            // ==========================================
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 50, 75);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 32;

            // ==========================================
            // 3. تنسيق ألوان الأسطر والتحديد
            // ==========================================
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 247, 252);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
            dgv.DefaultCellStyle.Font = new Font("Tahoma", 9F, FontStyle.Regular);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 128, 185);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            // ==========================================
            // 4. إعدادات العمود الجانبي (أرقام الصفوف)
            // ==========================================
            dgv.RowHeadersVisible = true;
            dgv.RowHeadersWidth = 38;
            dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.RowHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 240, 245);
            dgv.RowHeadersDefaultCellStyle.ForeColor = Color.FromArgb(50, 65, 80);
            dgv.RowHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.RowTemplate.Height = 26;

            // ==========================================
            // 5. فك وربط الأحداث لضمان عدم تكرار الاستدعاء
            // ==========================================
            // ==========================================
            // 5. فك وربط الأحداث لضمان عدم تكرار الاستدعاء
            // ==========================================

            // أ) ربط حدث الرسم الوهمي باستخدام Lambda Expression لتمرير عدد الأسطر
            dgv.Paint -= (sender, e) => Dgv_Paint_DrawEmptyRows(sender, e, targetRowCount);
            dgv.Paint += (sender, e) => Dgv_Paint_DrawEmptyRows(sender, e, targetRowCount);


        }

        // دالة رسم الأسطر والشبكة والأعمدة الفاصلة
        private static void Dgv_Paint_DrawEmptyRows(object sender, PaintEventArgs e, int targetRowCount)
        {
            DataGridView dgv = sender as DataGridView;
            if (dgv == null) return;

            int currentRowCount = dgv.Rows.Count;
            if (currentRowCount >= targetRowCount) return;

            Color rowColor1 = Color.White;
            Color rowColor2 = Color.FromArgb(242, 247, 252);
            Color headerBgColor = Color.FromArgb(235, 240, 245);

            int rowHeight = dgv.RowTemplate.Height;
            int headerHeight = dgv.ColumnHeadersVisible ? dgv.ColumnHeadersHeight : 0;
            int headerWidth = dgv.RowHeadersVisible ? dgv.RowHeadersWidth : 0;
            bool isRtl = dgv.RightToLeft == RightToLeft.Yes;

            for (int i = currentRowCount; i < targetRowCount; i++)
            {
                int y = headerHeight + (i * rowHeight);

                int dataAreaLeft = isRtl ? 0 : headerWidth;
                int dataAreaWidth = dgv.Width - headerWidth;
                int rowHeaderX = isRtl ? (dgv.Width - headerWidth) : 0;

                // أ) رسم خلفية الصف
                Color currentColor = (i % 2 == 0) ? rowColor1 : rowColor2;
                using (SolidBrush brush = new SolidBrush(currentColor))
                {
                    e.Graphics.FillRectangle(brush, dataAreaLeft, y, dataAreaWidth, rowHeight);
                }

                // ب) رسم العمود الجانبي ورقم الصف
                if (dgv.RowHeadersVisible)
                {
                    using (SolidBrush headerBrush = new SolidBrush(headerBgColor))
                    {
                        e.Graphics.FillRectangle(headerBrush, rowHeaderX, y, headerWidth, rowHeight);
                    }

                    string rowNumber = (i + 1).ToString();
                    SizeF size = e.Graphics.MeasureString(rowNumber, dgv.Font);
                    float xText = rowHeaderX + (headerWidth - size.Width) / 2;
                    float yText = y + (rowHeight - size.Height) / 2;

                    using (SolidBrush textBrush = new SolidBrush(dgv.RowHeadersDefaultCellStyle.ForeColor))
                    {
                        e.Graphics.DrawString(rowNumber, dgv.Font, textBrush, xText, yText);
                    }

                    using (Pen gridPen = new Pen(dgv.GridColor))
                    {
                        e.Graphics.DrawLine(gridPen, rowHeaderX, y + rowHeight - 1, rowHeaderX + headerWidth, y + rowHeight - 1);
                        int verticalLineX = isRtl ? rowHeaderX : headerWidth - 1;
                        e.Graphics.DrawLine(gridPen, verticalLineX, y, verticalLineX, y + rowHeight);
                    }
                }

                // جـ) رسم الخط الفاصل الأفقي
                using (Pen gridPen = new Pen(dgv.GridColor))
                {
                    e.Graphics.DrawLine(gridPen, dataAreaLeft, y + rowHeight - 1, dataAreaLeft + dataAreaWidth, y + rowHeight - 1);
                }

                // د) رسم الخطوط الرأسية بين الأعمدة
                using (Pen gridPen = new Pen(dgv.GridColor))
                {
                    if (isRtl)
                    {
                        int currentX = dgv.Width - headerWidth;
                        foreach (DataGridViewColumn col in dgv.Columns)
                        {
                            if (col.Visible)
                            {
                                currentX -= col.Width;
                                e.Graphics.DrawLine(gridPen, currentX, y, currentX, y + rowHeight);
                            }
                        }
                    }
                    else
                    {
                        int currentX = headerWidth;
                        foreach (DataGridViewColumn col in dgv.Columns)
                        {
                            if (col.Visible)
                            {
                                currentX += col.Width;
                                e.Graphics.DrawLine(gridPen, currentX - 1, y, currentX - 1, y + rowHeight);
                            }
                        }
                    }
                }
            }
        }

        // دالة رسم أرقام الصفوف للأسطر الحقيقية
        private static void Dgv_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            if (dgv == null) return;

            string rowNumber = (e.RowIndex + 1).ToString();
            SizeF size = e.Graphics.MeasureString(rowNumber, dgv.Font);

            float x = e.RowBounds.Left + (dgv.RowHeadersWidth - size.Width) / 2;
            float y = e.RowBounds.Top + (e.RowBounds.Height - size.Height) / 2;

            using (SolidBrush brush = new SolidBrush(dgv.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString(rowNumber, dgv.Font, brush, x, y);
            }
        }
    }
}

