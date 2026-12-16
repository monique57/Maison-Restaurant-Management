using System.Drawing;

namespace Maison;

public static class Theme
{
    public static readonly Color Wine =
        Color.FromArgb(73, 29, 44);

    public static readonly Color Olive =
        Color.FromArgb(98, 107, 70);

    public static readonly Color Cream =
        Color.FromArgb(243, 235, 221);

    public static readonly Color Gold =
        Color.FromArgb(188, 154, 96);

    public static Button Button(string name, Action action)
    {
        var button = new Button
        {
            Text = name,
            AutoSize = true,
            MinimumSize = new Size(105, 38),
            BackColor = Wine,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Padding = new Padding(10, 0, 10, 0),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };

        button.FlatAppearance.BorderSize = 0;

        button.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(113, 57, 75);

        button.FlatAppearance.MouseDownBackColor =
            Olive;

        button.Click += (_, _) => action();

        return button;
    }

    public static DataGridView Grid()
    {
        return new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            RowHeadersVisible = false,

            SelectionMode =
                DataGridViewSelectionMode.FullRowSelect,

            AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill,

            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,

            CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal,

            GridColor = Color.FromArgb(230, 225, 215),

            EnableHeadersVisualStyles = false,

            ColumnHeadersHeight = 42,

            ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing,

            RowTemplate = new DataGridViewRow
            {
                Height = 36
            },

            ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Olive,
                    ForeColor = Color.White,
                    Font = new Font(
                        "Segoe UI", 10, FontStyle.Bold),
                    SelectionBackColor = Olive,
                    SelectionForeColor = Color.White
                },

            DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.White,
                    ForeColor = Wine,
                    SelectionBackColor = Wine,
                    SelectionForeColor = Color.White,
                    Font = new Font("Segoe UI", 10)
                },

            AlternatingRowsDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Cream
                }
        };
    }
}
