using System;
using System.Drawing;
using System.Windows.Forms;

namespace kur
{
    public static class ModernMessageBox
    {
        public static DialogResult Show(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            using (Form form = new Form())
            {
                form.Text = caption;
                form.Size = new Size(400, 200);
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;
                form.MinimizeBox = false;
                form.BackColor = Color.FromArgb(240, 240, 245);
                form.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

                // Иконка
                PictureBox pictureBox = new PictureBox();
                pictureBox.Size = new Size(32, 32);
                pictureBox.Location = new Point(20, 20);
                
                switch (icon)
                {
                    case MessageBoxIcon.Information:
                        pictureBox.Image = SystemIcons.Information.ToBitmap();
                        break;
                    case MessageBoxIcon.Error:
                        pictureBox.Image = SystemIcons.Error.ToBitmap();
                        break;
                    case MessageBoxIcon.Warning:
                        pictureBox.Image = SystemIcons.Warning.ToBitmap();
                        break;
                    case MessageBoxIcon.Question:
                        pictureBox.Image = SystemIcons.Question.ToBitmap();
                        break;
                    default:
                        pictureBox.Image = SystemIcons.Application.ToBitmap();
                        break;
                }
                
                form.Controls.Add(pictureBox);

                // Сообщение
                Label labelMessage = new Label();
                labelMessage.Text = message;
                labelMessage.Location = new Point(70, 20);
                labelMessage.Size = new Size(300, 80);
                labelMessage.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                labelMessage.ForeColor = Color.FromArgb(33, 33, 33);
                form.Controls.Add(labelMessage);

                // Кнопки
                int buttonY = 120;
                int buttonSpacing = 10;
                int totalButtonWidth = 0;
                
                Button[] buttonsArray = new Button[0];
                
                if (buttons == MessageBoxButtons.OK || buttons == MessageBoxButtons.OKCancel)
                {
                    totalButtonWidth = 80 + buttonSpacing + (buttons == MessageBoxButtons.OKCancel ? 80 : 0);
                    buttonsArray = new Button[buttons == MessageBoxButtons.OKCancel ? 2 : 1];
                    
                    buttonsArray[0] = new Button();
                    buttonsArray[0].Text = "OK";
                    buttonsArray[0].Size = new Size(80, 30);
                    buttonsArray[0].Location = new Point((400 - totalButtonWidth) / 2, buttonY);
                    buttonsArray[0].BackColor = Color.FromArgb(245, 245, 245);
                    buttonsArray[0].ForeColor = Color.FromArgb(51, 51, 51);
                    buttonsArray[0].FlatStyle = FlatStyle.Flat;
                    buttonsArray[0].FlatAppearance.BorderSize = 1;
                    buttonsArray[0].FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
                    buttonsArray[0].Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    buttonsArray[0].DialogResult = DialogResult.OK;
                    
                    if (buttons == MessageBoxButtons.OKCancel)
                    {
                        buttonsArray[1] = new Button();
                        buttonsArray[1].Text = "Отмена";
                        buttonsArray[1].Size = new Size(80, 30);
                        buttonsArray[1].Location = new Point(buttonsArray[0].Right + buttonSpacing, buttonY);
                        buttonsArray[1].BackColor = Color.FromArgb(245, 245, 245);
                        buttonsArray[1].ForeColor = Color.FromArgb(51, 51, 51);
                        buttonsArray[1].FlatStyle = FlatStyle.Flat;
                        buttonsArray[1].FlatAppearance.BorderSize = 1;
                        buttonsArray[1].FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
                        buttonsArray[1].Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        buttonsArray[1].DialogResult = DialogResult.Cancel;
                    }
                }
                else if (buttons == MessageBoxButtons.YesNo || buttons == MessageBoxButtons.YesNoCancel)
                {
                    totalButtonWidth = 80 + buttonSpacing + 80 + (buttons == MessageBoxButtons.YesNoCancel ? buttonSpacing + 80 : 0);
                    int buttonCount = buttons == MessageBoxButtons.YesNoCancel ? 3 : 2;
                    buttonsArray = new Button[buttonCount];
                    
                    for (int i = 0; i < buttonCount; i++)
                    {
                        buttonsArray[i] = new Button();
                        buttonsArray[i].Size = new Size(80, 30);
                        buttonsArray[i].Location = new Point((400 - totalButtonWidth) / 2 + i * (80 + buttonSpacing), buttonY);
                        buttonsArray[i].BackColor = Color.FromArgb(245, 245, 245);
                        buttonsArray[i].ForeColor = Color.FromArgb(51, 51, 51);
                        buttonsArray[i].FlatStyle = FlatStyle.Flat;
                        buttonsArray[i].FlatAppearance.BorderSize = 1;
                        buttonsArray[i].FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
                        buttonsArray[i].Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        
                        if (i == 0)
                            buttonsArray[i].Text = "Да";
                        else if (i == 1)
                            buttonsArray[i].Text = buttons == MessageBoxButtons.YesNoCancel ? "Нет" : "Нет";
                        else
                            buttonsArray[i].Text = "Отмена";
                    }
                    
                    buttonsArray[0].DialogResult = DialogResult.Yes;
                    buttonsArray[1].DialogResult = DialogResult.No;
                    if (buttonCount == 3)
                        buttonsArray[2].DialogResult = DialogResult.Cancel;
                }

                foreach (var btn in buttonsArray)
                {
                    form.Controls.Add(btn);
                }

                return form.ShowDialog();
            }
        }

        public static DialogResult Show(string message, string caption)
        {
            return Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static DialogResult Show(string message)
        {
            return Show(message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
