using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;

namespace Maison;

public static class ReceiptService
{
    public static void Show(Database db, long orderId, Form owner)
    {
        var order = db.Query(
            @"SELECT o.Id, o.CreatedAt, o.Status,
              t.Name AS TableName, u.Username
              FROM Orders o
              JOIN DiningTables t ON t.Id=o.TableId
              JOIN Users u ON u.Id=o.UserId
              WHERE o.Id=$id",
            ("$id", orderId));

        if (order.Rows.Count == 0)
            throw new ArgumentException("Order not found.");

        var row = order.Rows[0];

        if (row["Status"].ToString() != "Paid")
            throw new ArgumentException(
                "Only paid orders can generate receipts.");

        var items = db.Query(
            @"SELECT m.Name, i.Quantity, i.UnitPriceCents
              FROM OrderItems i
              JOIN MenuItems m ON m.Id=i.MenuItemId
              WHERE i.OrderId=$id",
            ("$id", orderId));

        var text = new StringBuilder();

        text.AppendLine("              M A I S O N");
        text.AppendLine("          RESTAURANT & DINING");
        text.AppendLine("             PAYMENT RECEIPT");
        text.AppendLine(new string('-', 44));
        text.AppendLine($"Order: #{orderId:D5}");
        text.AppendLine($"Order date: {row["CreatedAt"]}");
        text.AppendLine($"Table: {row["TableName"]}");
        text.AppendLine($"Served by: {row["Username"]}");
        text.AppendLine("Payment status: PAID");
        text.AppendLine(new string('-', 44));

        long total = 0;

        foreach (DataRow item in items.Rows)
        {
            string name = Convert.ToString(item["Name"]) ?? "";
            long qty = Convert.ToInt64(item["Quantity"]);
            long price = Convert.ToInt64(item["UnitPriceCents"]);
            long subtotal = qty * price;

            total += subtotal;

            for (int i = 0; i < name.Length; i += 44)
                text.AppendLine(name.Substring(
                    i, Math.Min(44, name.Length - i)));

            text.AppendLine(
                $"{qty} x {price / 100m:N2} = {subtotal / 100m:N2}");

            text.AppendLine();
        }

        text.AppendLine(new string('-', 44));
        text.AppendLine($"TOTAL: {total / 100m:N2} TRY");
        text.AppendLine(new string('-', 44));
        text.AppendLine("    Thank you for dining with us!");
        text.AppendLine("    Serve better. Manage smarter.");

        using var form = new Form {
            Text = $"Maison | Receipt #{orderId:D5}",
            StartPosition = FormStartPosition.CenterParent,
            ClientSize = new Size(540, 650),
            BackColor = Theme.Cream
        };

        var receipt = new RichTextBox {
            Dock = DockStyle.Fill,
            Text = text.ToString(),
            Font = new Font("Consolas", 11),
            BackColor = Color.White,
            ReadOnly = true,
            WordWrap = false
        };

        var bar = new FlowLayoutPanel {
            Dock = DockStyle.Bottom,
            Height = 65,
            Padding = new Padding(8),
            BackColor = Theme.Cream
        };

        using var document = new PrintDocument();
        using var printFont = new Font("Consolas", 10);

        document.DocumentName = $"Maison Receipt {orderId}";

        string[] lines = text.ToString().Replace(
            "\r", "").Split('\n');

        int currentLine = 0;

        document.BeginPrint += (_, _) => currentLine = 0;

        document.PrintPage += (_, e) =>
        {
            var graphics = e.Graphics!;
            float y = e.MarginBounds.Top;
            float height = printFont.GetHeight(graphics);

            while (currentLine < lines.Length &&
                   y + height <= e.MarginBounds.Bottom)
            {
                graphics.DrawString(
                    lines[currentLine],
                    printFont,
                    Brushes.Black,
                    e.MarginBounds.Left,
                    y);

                currentLine++;
                y += height;
            }

            e.HasMorePages = currentLine < lines.Length;
        };

        void SafePrint(Action action)
        {
            try { action(); }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Maison Printing");
            }
        }

        bar.Controls.Add(Theme.Button("Print preview", () =>
            SafePrint(() =>
            {
                using var preview = new PrintPreviewDialog {
                    Document = document,
                    Width = 850,
                    Height = 700
                };

                preview.ShowDialog(form);
            })));

        bar.Controls.Add(Theme.Button("Print / PDF", () =>
            SafePrint(() =>
            {
                using var dialog = new PrintDialog {
                    Document = document,
                    UseEXDialog = true
                };

                if (dialog.ShowDialog(form) == DialogResult.OK)
                    document.Print();
            })));

        bar.Controls.Add(Theme.Button("Close", () => form.Close()));

        form.Controls.Add(receipt);
        form.Controls.Add(bar);

        form.ShowDialog(owner);
    }
}
