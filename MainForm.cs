using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;

namespace Maison;

public sealed class MainForm : Form
{
    readonly Database db; readonly Session user; readonly OrderService orders;
    readonly Panel content = new() { Dock=DockStyle.Fill,Padding=new Padding(22),BackColor=Theme.Cream };
    public bool LogoutRequested { get; private set; }
    public MainForm(Database database,Session session)
    {
        db=database; user=session; orders=new OrderService(db,user);
        Text="Maison | Restaurant Management"; StartPosition=FormStartPosition.CenterScreen;
        ClientSize=new Size(1180,740); MinimumSize=new Size(950,650); Font=new Font("Segoe UI",10);
        var sidebar=new FlowLayoutPanel { Dock=DockStyle.Left,Width=195,BackColor=Theme.Wine,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(12,20,12,10) };
        sidebar.Controls.Add(new Label { Text="MAISON",ForeColor=Color.White,Font=new Font("Georgia",23),AutoSize=true });
        sidebar.Controls.Add(new Label { Text=$"{user.Username}\n{user.Role}",ForeColor=Color.Wheat,AutoSize=true,Margin=new Padding(3,8,3,20) });
        void Nav(string name,Action action) { var b=Theme.Button(name,()=>Safe(action)); b.Width=165; b.Height=43; b.TextAlign=ContentAlignment.MiddleLeft; sidebar.Controls.Add(b); }
        Nav("Dashboard",Dashboard); Nav("Menu & categories",MenuPage); Nav("Dining tables",TablesPage); Nav("Orders",OrdersPage); Nav("Sales reports",ReportsPage);
        if(user.IsAdmin) Nav("Staff accounts",UsersPage);
        Nav("Sign out",()=> { LogoutRequested=true; Close(); });
        Controls.Add(content); Controls.Add(sidebar); Dashboard();
    }
    void Safe(Action action) { try { action(); } catch(Exception ex) { MessageBox.Show(ex.Message,"Maison",MessageBoxButtons.OK,MessageBoxIcon.Warning); } }
    void AdminOnly() { if(!user.IsAdmin) throw new UnauthorizedAccessException("Administrator access required."); }
    TableLayoutPanel Page(string heading,string subtitle)
    {
        while(content.Controls.Count>0) content.Controls[0].Dispose();
        var p=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=1,RowCount=2 };
        p.RowStyles.Add(new RowStyle(SizeType.Absolute,78)); p.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        var h=new FlowLayoutPanel { Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false };
        h.Controls.Add(new Label { Text=heading,AutoSize=true,Font=new Font("Georgia",23),ForeColor=Theme.Wine });
        h.Controls.Add(new Label { Text=subtitle,AutoSize=true,ForeColor=Color.DimGray }); p.Controls.Add(h,0,0); content.Controls.Add(p); return p;
    }
    static FlowLayoutPanel Bar()=>new() { Dock=DockStyle.Fill,AutoScroll=true,WrapContents=true,Padding=new Padding(0,4,0,4) };
    static TableLayoutPanel WithBar(Control grid,Control bar,int height=62)
    {
        var p=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=1,RowCount=2 };
        p.RowStyles.Add(new RowStyle(SizeType.Absolute,height));p.RowStyles.Add(new RowStyle(SizeType.Percent,100));p.Controls.Add(bar,0,0);p.Controls.Add(grid,0,1);return p;
    }
    static void Btn(FlowLayoutPanel bar,string title,Action action)=>bar.Controls.Add(Theme.Button(title,action));
    static long Id(DataGridView g)=>g.CurrentRow is null?throw new ArgumentException("Select a row first."):Convert.ToInt64(g.CurrentRow.Cells["Id"].Value);
    static string Cell(DataGridView g,string col)=>g.CurrentRow is null?throw new ArgumentException("Select a row first."):Convert.ToString(g.CurrentRow.Cells[col].Value)??"";
    static void Confirm(string question,Action action) { if(MessageBox.Show(question,"Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes) action(); }
    static string Money(long cents)=>(cents/100m).ToString("N2",CultureInfo.InvariantCulture)+" TRY";
    static ComboBox Choice(DataTable data,string display="Name")=>new() { DropDownStyle=ComboBoxStyle.DropDownList,Width=175,DataSource=data,DisplayMember=display,ValueMember="Id" };
    static long Selected(ComboBox c)=>c.SelectedValue is null?throw new ArgumentException("Select a value."):Convert.ToInt64(c.SelectedValue);
    void Dashboard()
    {
        var p = Page("Overview", "Restaurant operations | " + DateTime.Today.ToString("dd MMMM yyyy"));

        var layout = new TableLayoutPanel {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var cards = new TableLayoutPanel {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1
        };

        for (int i = 0; i < 4; i++)
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        void Card(int col, string label, string value)
        {
            var panel = new FlowLayoutPanel {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            panel.Controls.Add(new Label {
                Text = label,
                AutoSize = true,
                ForeColor = Theme.Olive
            });

            panel.Controls.Add(new Label {
                Text = value,
                AutoSize = true,
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Theme.Wine
            });

            cards.Controls.Add(panel, col, 0);
        }

        Card(0, "Active dishes", db.Scalar("SELECT COUNT(*) FROM MenuItems WHERE Active=1").ToString());

        Card(1, "Open orders", db.Scalar("SELECT COUNT(*) FROM Orders WHERE Status='Open'").ToString());

        Card(2, "Available tables", db.Scalar("SELECT COUNT(*) FROM DiningTables t WHERE NOT EXISTS(SELECT 1 FROM Orders o WHERE o.TableId=t.Id AND o.Status='Open')").ToString());

        Card(3, "Total paid sales", Money(db.Scalar("SELECT COALESCE(SUM(i.Quantity*i.UnitPriceCents),0) FROM Orders o JOIN OrderItems i ON i.OrderId=o.Id WHERE o.Status='Paid'")));

        layout.Controls.Add(cards, 0, 0);

        var actions = Bar();
        Btn(actions, "Manage orders", () => Safe(OrdersPage));
        Btn(actions, "Dining tables", () => Safe(TablesPage));
        Btn(actions, "Sales reports", () => Safe(ReportsPage));
        Btn(actions, "Refresh", () => Safe(Dashboard));

        layout.Controls.Add(actions, 0, 1);

        var details = new TableLayoutPanel {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };

        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

        TableLayoutPanel Section(string title)
        {
            var section = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            section.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            section.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            section.Controls.Add(new Label {
                Text = title,
                AutoSize = true,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Theme.Wine
            }, 0, 0);

            return section;
        }

        var recent = Section("Recent orders");
        var grid = Theme.Grid();

        grid.DataSource = db.Query("SELECT o.Id AS [Order], t.Name AS [Table], o.Status, COALESCE(SUM(i.Quantity*i.UnitPriceCents),0)/100.0 AS [Total TRY] FROM Orders o JOIN DiningTables t ON t.Id=o.TableId LEFT JOIN OrderItems i ON i.OrderId=o.Id GROUP BY o.Id,t.Name,o.Status ORDER BY o.Id DESC LIMIT 8");

        recent.Controls.Add(grid, 0, 1);
        details.Controls.Add(recent, 0, 0);

        var best = Section("Best-selling dishes");

        var chart = new FlowLayoutPanel {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true
        };

        var data = db.Query("SELECT m.Name, SUM(i.Quantity) AS Units FROM OrderItems i JOIN Orders o ON o.Id=i.OrderId JOIN MenuItems m ON m.Id=i.MenuItemId WHERE o.Status='Paid' GROUP BY m.Id,m.Name ORDER BY Units DESC LIMIT 5");

        long max = data.Rows.Count == 0 ? 1 : Math.Max(1, data.Rows.Cast<DataRow>().Max(r => Convert.ToInt64(r["Units"])));

        if (data.Rows.Count == 0)
            chart.Controls.Add(new Label {
                Text = "No paid orders yet.",
                AutoSize = true
            });

        foreach (DataRow row in data.Rows)
        {
            long units = Convert.ToInt64(row["Units"]);

            chart.Controls.Add(new Label {
                Text = $"{row["Name"]} - {units} sold",
                AutoSize = true,
                ForeColor = Theme.Wine
            });

            chart.Controls.Add(new Panel {
                BackColor = Theme.Olive,
                Width = Math.Max(5, (int)(180.0 * units / max)),
                Height = 12,
                Margin = new Padding(3, 0, 3, 16)
            });
        }

        best.Controls.Add(chart, 0, 1);
        details.Controls.Add(best, 1, 0);
        layout.Controls.Add(details, 0, 2);
        p.Controls.Add(layout, 0, 1);
    }
    void MenuPage()
    {
        var p=Page("Menu & categories","Manage dishes, prices and availability.");var grid=Theme.Grid(); var bar=Bar();
        var filterBar = Bar();

        var search = new TextBox {
            Width = 210,
            PlaceholderText = "Search dishes..."
        };

        var categoryFilter = new ComboBox {
            Width = 155,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        var availabilityFilter = new ComboBox {
            Width = 135,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        availabilityFilter.Items.AddRange(new object[] {
            "All items", "Available", "Unavailable"
        });

        availabilityFilter.SelectedIndex = 0;

        var countLabel = new Label {
            AutoSize = true,
            ForeColor = Theme.Olive,
            Margin = new Padding(8, 12, 3, 3)
        };

        bool loadingCategories = false;

        void ReloadCategories()
        {
            loadingCategories = true;

            try
            {
                string previous = categoryFilter.Text;

                categoryFilter.Items.Clear();
                categoryFilter.Items.Add("All categories");

                foreach (DataRow row in db.Query(
                    "SELECT Name FROM Categories ORDER BY Name").Rows)
                {
                    categoryFilter.Items.Add(
                        Convert.ToString(row["Name"]) ?? "");
                }

                int index = categoryFilter.Items.IndexOf(previous);
                categoryFilter.SelectedIndex = index < 0 ? 0 : index;
            }
            finally
            {
                loadingCategories = false;
            }
        }

        void Refresh()
        {
            if (loadingCategories) return;

            int active = availabilityFilter.SelectedIndex == 1
                ? 1
                : availabilityFilter.SelectedIndex == 2 ? 0 : -1;

            var data = db.Query(
                @"SELECT m.Id, m.Name,
                  c.Name AS Category,
                  m.PriceCents/100.0 AS Price,
                  m.Active
                  FROM MenuItems m
                  JOIN Categories c ON c.Id=m.CategoryId
                  WHERE instr(lower(m.Name), lower($search)) > 0
                  AND ($all=1 OR c.Name=$category)
                  AND ($active=-1 OR m.Active=$active)
                  ORDER BY c.Name, m.Name",
                ("$search", search.Text.Trim()),
                ("$all", categoryFilter.SelectedIndex <= 0 ? 1 : 0),
                ("$category", categoryFilter.Text),
                ("$active", active));

            grid.DataSource = data;

            long total = db.Scalar(
                "SELECT COUNT(*) FROM MenuItems");

            countLabel.Text =
                $"Showing {data.Rows.Count} of {total} dishes";

            if (grid.Columns.Contains("Price"))
                if (grid.Columns["Price"] is DataGridViewColumn col294) { col294.DefaultCellStyle.Format = "N2"; }

            if (grid.Columns.Contains("Active"))
                if (grid.Columns["Active"] is DataGridViewColumn col297) { col297.HeaderText = "Available (1=Yes)"; }
        }

        filterBar.Controls.Add(search);
        filterBar.Controls.Add(categoryFilter);
        filterBar.Controls.Add(availabilityFilter);

        Btn(filterBar, "Clear filters", () => Safe(() =>
        {
            search.Clear();
            categoryFilter.SelectedIndex = 0;
            availabilityFilter.SelectedIndex = 0;
            Refresh();
        }));

        filterBar.Controls.Add(countLabel);

        ReloadCategories();

        search.TextChanged += (_, _) => Safe(Refresh);

        categoryFilter.SelectedIndexChanged +=
            (_, _) => Safe(Refresh);

        availabilityFilter.SelectedIndexChanged +=
            (_, _) => Safe(Refresh);

        Refresh();
        if(user.IsAdmin)
        {
            void Edit(bool existing)
            {
                AdminOnly();long id=existing?Id(grid):0; var category=Choice(db.Query("SELECT Id,Name FROM Categories ORDER BY Name"));
                var name=new TextBox{Text=existing?Cell(grid,"Name"):""};var price=new NumericUpDown{Minimum=0.01m,Maximum=100000m,DecimalPlaces=2,Value=existing?Convert.ToDecimal(grid.CurrentRow!.Cells["Price"].Value):100m};
                var active=new CheckBox{Checked=!existing||Convert.ToInt64(grid.CurrentRow!.Cells["Active"].Value)==1,Text="Available for orders",AutoSize=true};
                if(existing) category.SelectedValue=db.Scalar("SELECT CategoryId FROM MenuItems WHERE Id=$id",("$id",id));
                if(!Editor.Show(existing?"Edit menu item":"New menu item",("Dish name",name),("Category",category),("Price (TRY)",price),("Availability",active)))return;
                if(string.IsNullOrWhiteSpace(name.Text))throw new ArgumentException("Dish name is required.");
                var args=new (string,object)[]{("$n",name.Text.Trim()),("$c",Selected(category)),("$p",(long)(price.Value*100)),("$a",active.Checked?1:0)};
                if(existing) db.Execute("UPDATE MenuItems SET Name=$n,CategoryId=$c,PriceCents=$p,Active=$a WHERE Id=$id",args.Append(("$id",(object)id)).ToArray());
                else db.Execute("INSERT INTO MenuItems(Name,CategoryId,PriceCents,Active) VALUES($n,$c,$p,$a)",args);
                Refresh();
            }
            Btn(bar,"Add dish",()=>Safe(()=>Edit(false)));Btn(bar,"Edit dish",()=>Safe(()=>Edit(true)));
            Btn(bar,"Delete dish",()=>Safe(()=> {AdminOnly();var id=Id(grid);Confirm("Delete unused menu item? Items used in orders must be deactivated instead.",()=>{db.Execute("DELETE FROM MenuItems WHERE Id=$id",("$id",id));Refresh();});}));
            Btn(bar,"Categories",()=>Safe(()=> { CategoriesDialog();ReloadCategories();Refresh(); }));
        }
        Btn(bar,"Refresh",()=>Safe(Refresh));var layout = new TableLayoutPanel {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 85));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 62));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        layout.Controls.Add(filterBar, 0, 0);
        layout.Controls.Add(bar, 0, 1);
        layout.Controls.Add(grid, 0, 2);

        p.Controls.Add(layout, 0, 1);
    }
    void CategoriesDialog()
    {
        AdminOnly();using var f=new Form{Text="Categories",StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(620,400),Font=Font};var grid=Theme.Grid();var bar=Bar();
        void Refresh()=>grid.DataSource=db.Query("SELECT Id,Name FROM Categories ORDER BY Name");
        void Edit(bool existing){long id=existing?Id(grid):0;var name=new TextBox{Text=existing?Cell(grid,"Name"):""};if(!Editor.Show("Category",("Name",name)))return;if(string.IsNullOrWhiteSpace(name.Text))throw new ArgumentException("Category name is required.");if(existing)db.Execute("UPDATE Categories SET Name=$n WHERE Id=$id",("$n",name.Text.Trim()),("$id",id));else db.Execute("INSERT INTO Categories(Name) VALUES($n)",("$n",name.Text.Trim()));Refresh();}
        Btn(bar,"Add",()=>Safe(()=>Edit(false)));Btn(bar,"Rename",()=>Safe(()=>Edit(true)));Btn(bar,"Delete",()=>Safe(()=>{long id=Id(grid);Confirm("Delete unused category?",()=>{db.Execute("DELETE FROM Categories WHERE Id=$id",("$id",id));Refresh();});}));f.Controls.Add(WithBar(grid,bar));Refresh();f.ShowDialog(this);
    }
    void TablesPage()
    {
        var p = Page("Dining tables",
            "Live restaurant seating and availability");

        var grid = Theme.Grid();
        var bar = Bar();

        var summary = new Label {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Theme.Wine,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var cards = new FlowLayoutPanel {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            BackColor = Theme.Cream
        };

        void Refresh()
        {
            var data = db.Query(
                "SELECT t.Id,t.Name,t.Capacity,CASE WHEN EXISTS(SELECT 1 FROM Orders o WHERE o.TableId=t.Id AND o.Status='Open') THEN 'Occupied' ELSE 'Available' END AS Status FROM DiningTables t ORDER BY t.Name");

            grid.DataSource = data;

            while (cards.Controls.Count > 0)
                cards.Controls[0].Dispose();

            int available = 0;

            foreach (DataRow row in data.Rows)
            {
                long id = Convert.ToInt64(row["Id"]);
                bool free = row["Status"].ToString() == "Available";

                if (free) available++;

                var card = new Button {
                    Width = 170,
                    Height = 100,
                    Margin = new Padding(7),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = free ? Theme.Olive : Theme.Wine,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    Text = $"{row["Name"]}\n{row["Capacity"]} seats\n{row["Status"]}",
                    Cursor = Cursors.Hand
                };

                card.FlatAppearance.BorderSize = 0;

                card.Click += (_, _) =>
                {
                    foreach (DataGridViewRow r in grid.Rows)
                    {
                        if (Convert.ToInt64(r.Cells["Id"].Value) == id)
                        {
                            grid.ClearSelection();
                            grid.CurrentCell = r.Cells["Name"];
                            r.Selected = true;
                            break;
                        }
                    }
                };

                cards.Controls.Add(card);
            }

            summary.Text =
                $"Total: {data.Rows.Count}     |     Available: {available}     |     Occupied: {data.Rows.Count - available}";
        }

        if (user.IsAdmin)
        {
            void Edit(bool existing)
            {
                AdminOnly();

                long id = existing ? Id(grid) : 0;

                var name = new TextBox {
                    Text = existing ? Cell(grid, "Name") : ""
                };

                var capacity = new NumericUpDown {
                    Minimum = 1,
                    Maximum = 30,
                    Value = existing
                        ? Convert.ToDecimal(grid.CurrentRow!.Cells["Capacity"].Value)
                        : 4
                };

                if (!Editor.Show("Dining table",
                    ("Name", name), ("Seats", capacity)))
                    return;

                if (string.IsNullOrWhiteSpace(name.Text))
                    throw new ArgumentException("Table name is required.");

                if (existing)
                    db.Execute(
                        "UPDATE DiningTables SET Name=$n,Capacity=$c WHERE Id=$id",
                        ("$n", name.Text.Trim()),
                        ("$c", (int)capacity.Value),
                        ("$id", id));
                else
                    db.Execute(
                        "INSERT INTO DiningTables(Name,Capacity) VALUES($n,$c)",
                        ("$n", name.Text.Trim()),
                        ("$c", (int)capacity.Value));

                Refresh();
            }

            Btn(bar, "Add table", () => Safe(() => Edit(false)));
            Btn(bar, "Edit table", () => Safe(() => Edit(true)));

            Btn(bar, "Delete table", () => Safe(() =>
            {
                AdminOnly();
                long id = Id(grid);

                Confirm("Delete unused table?", () =>
                {
                    db.Execute(
                        "DELETE FROM DiningTables WHERE Id=$id",
                        ("$id", id));

                    Refresh();
                });
            }));
        }

        Btn(bar, "Refresh", () => Safe(Refresh));

        var layout = new TableLayoutPanel {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 40));

        layout.Controls.Add(summary, 0, 0);
        layout.Controls.Add(cards, 0, 1);
        layout.Controls.Add(bar, 0, 2);
        layout.Controls.Add(grid, 0, 3);

        p.Controls.Add(layout, 0, 1);

        Refresh();
    }
    void OrdersPage()
    {
        var p=Page("Orders","Create orders, review line items and record settlement.");var grid=Theme.Grid();var bar=Bar();
        void Refresh()=>grid.DataSource=db.Query("SELECT o.Id,t.Name AS DiningTable,u.Username,o.CreatedAt,o.Status,COALESCE(SUM(i.Quantity*i.UnitPriceCents),0)/100.0 AS Total FROM Orders o JOIN DiningTables t ON t.Id=o.TableId JOIN Users u ON u.Id=o.UserId LEFT JOIN OrderItems i ON i.OrderId=o.Id GROUP BY o.Id ORDER BY o.Id DESC");Refresh();
        Btn(bar,"New order",()=>Safe(()=>{NewOrder();Refresh();}));Btn(bar,"View items",()=>Safe(()=>{var id=Id(grid);using var f=new Form{Text=$"Order #{id}",ClientSize=new Size(720,420),StartPosition=FormStartPosition.CenterParent,Font=Font};var g=Theme.Grid();g.DataSource=db.Query("SELECT m.Name,i.Quantity,i.UnitPriceCents/100.0 AS UnitPrice,i.Quantity*i.UnitPriceCents/100.0 AS LineTotal FROM OrderItems i JOIN MenuItems m ON m.Id=i.MenuItemId WHERE i.OrderId=$id",("$id",id));f.Controls.Add(g);f.ShowDialog(this);}));
        Btn(bar,"Receipt",()=>Safe(()=>ReceiptService.Show(db,Id(grid),this)));
        Btn(bar,"Mark paid",()=>Safe(()=>{long id=Id(grid);Confirm("Confirm payment was received?",()=>{orders.Close(id,"Paid");Refresh();});}));
        Btn(bar,"Cancel order",()=>Safe(()=>{long id=Id(grid);Confirm("Cancel this open order?",()=>{orders.Close(id,"Cancelled");Refresh();});}));Btn(bar,"Refresh",()=>Safe(Refresh));p.Controls.Add(WithBar(grid,bar),0,1);
    }
    void NewOrder()
    {
        using var f = new Form {
            Text = "MAISON | Point of Sale",
            ClientSize = new Size(1000, 620),
            MinimumSize = new Size(800, 550),
            StartPosition = FormStartPosition.CenterParent,
            Font = new Font("Segoe UI", 10),
            BackColor = Theme.Cream
        };

        var lines = new List<BasketLine>();
        var menuGrid = Theme.Grid();
        var basketGrid = Theme.Grid();

        var table = Choice(db.Query(
            @"SELECT t.Id,t.Name
              FROM DiningTables t
              WHERE NOT EXISTS(
                  SELECT 1 FROM Orders o
                  WHERE o.TableId=t.Id
                  AND o.Status='Open')
              ORDER BY t.Name"));

        var search = new TextBox {
            Width = 220,
            PlaceholderText = "Search dishes..."
        };

        var qty = new NumericUpDown {
            Minimum = 1,
            Maximum = 99,
            Value = 1,
            Width = 65
        };

        var total = new Label {
            AutoSize = true,
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Theme.Wine,
            Margin = new Padding(8)
        };

        var count = new Label {
            AutoSize = true,
            ForeColor = Theme.Olive,
            Margin = new Padding(8, 16, 8, 8)
        };

        void RefreshMenu()
        {
            menuGrid.DataSource = db.Query(
                @"SELECT m.Id,m.Name AS Dish,
                  c.Name AS Category,
                  m.PriceCents/100.0 AS Price,
                  m.PriceCents
                  FROM MenuItems m
                  JOIN Categories c ON c.Id=m.CategoryId
                  WHERE m.Active=1
                  AND instr(lower(m.Name),lower($s))>0
                  ORDER BY c.Name,m.Name",
                ("$s", search.Text.Trim()));

            if (menuGrid.Columns["Id"] is DataGridViewColumn col603) { col603.Visible = false; }
            if (menuGrid.Columns["PriceCents"] is DataGridViewColumn col604) { col604.Visible = false; }
            if (menuGrid.Columns["Price"] is DataGridViewColumn col605) { col605.DefaultCellStyle.Format = "N2"; }
        }

        void RefreshBasket()
        {
            basketGrid.DataSource = lines.Select(l => new {
                Id = l.MenuId,
                Dish = l.Name,
                Quantity = l.Quantity,
                Price = l.PriceCents / 100m,
                Total = l.PriceCents * l.Quantity / 100m
            }).ToList();

            if (basketGrid.Columns.Contains("Id"))
                if (basketGrid.Columns["Id"] is DataGridViewColumn col619) { col619.Visible = false; }

            if (basketGrid.Columns.Contains("Price"))
                if (basketGrid.Columns["Price"] is DataGridViewColumn col622) { col622.DefaultCellStyle.Format = "N2"; }

            if (basketGrid.Columns.Contains("Total"))
                if (basketGrid.Columns["Total"] is DataGridViewColumn col625) { col625.DefaultCellStyle.Format = "N2"; }

            total.Text = Money(lines.Sum(
                l => l.PriceCents * l.Quantity));

            count.Text = $"{lines.Sum(l => l.Quantity)} items";
        }

        void AddItem()
        {
            long id = Id(menuGrid);
            string name = Cell(menuGrid, "Dish");

            long price = Convert.ToInt64(
                menuGrid.CurrentRow!.Cells["PriceCents"].Value);

            int index = lines.FindIndex(l => l.MenuId == id);

            int amount = (index < 0 ? 0 :
                lines[index].Quantity) + (int)qty.Value;

            if (amount > 99)
                throw new ArgumentException(
                    "Maximum quantity is 99 per dish.");

            var item = new BasketLine(id,name,price,amount);

            if (index < 0)
                lines.Add(item);
            else
                lines[index] = item;

            RefreshBasket();
        }

        void ChangeQuantity(int change)
        {
            long id = Id(basketGrid);

            int index = lines.FindIndex(
                l => l.MenuId == id);

            if (index < 0) return;

            var item = lines[index];
            int amount = item.Quantity + change;

            if (amount > 99)
                throw new ArgumentException(
                    "Maximum quantity is 99.");

            if (amount <= 0)
                lines.RemoveAt(index);
            else
                lines[index] = item with {
                    Quantity = amount
                };

            RefreshBasket();

            foreach (DataGridViewRow row in basketGrid.Rows)
            {
                if (Convert.ToInt64(row.Cells["Id"].Value) == id)
                {
                    basketGrid.CurrentCell = row.Cells["Dish"];
                    row.Selected = true;
                    break;
                }
            }
        }

        var layout = new TableLayoutPanel {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            Padding = new Padding(12)
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 52));

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 48));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 70));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 90));

        var header = Bar();

        header.Controls.Add(new Label {
            Text = "POINT OF SALE",
            Font = new Font("Georgia", 20),
            ForeColor = Theme.Wine,
            AutoSize = true
        });

        header.Controls.Add(new Label {
            Text = "Dining table:",
            AutoSize = true,
            Margin = new Padding(12)
        });

        header.Controls.Add(table);

        layout.Controls.Add(header, 0, 0);
        layout.SetColumnSpan(header, 2);

        var menuBar = Bar();

        menuBar.Controls.Add(search);
        menuBar.Controls.Add(qty);

        Btn(menuBar, "Add item", () => Safe(AddItem));

        var basketBar = Bar();

        Btn(basketBar, "+1", () =>
            Safe(() => ChangeQuantity(1)));

        Btn(basketBar, "-1", () =>
            Safe(() => ChangeQuantity(-1)));

        Btn(basketBar, "Remove", () => Safe(() =>
        {
            long id = Id(basketGrid);
            lines.RemoveAll(l => l.MenuId == id);
            RefreshBasket();
        }));

        Btn(basketBar, "Clear", () => Safe(() =>
        {
            Confirm("Clear the current basket?", () =>
            {
                lines.Clear();
                RefreshBasket();
            });
        }));

        layout.Controls.Add(
            WithBar(menuGrid,menuBar,85), 0, 1);

        layout.Controls.Add(
            WithBar(basketGrid,basketBar,85), 1, 1);

        var footer = Bar();

        footer.Controls.Add(count);
        footer.Controls.Add(total);

        Btn(footer, "SAVE ORDER", () => Safe(() =>
        {
            if (lines.Count == 0)
                throw new ArgumentException(
                    "Add at least one dish.");

            if (table.SelectedIndex < 0)
                throw new ArgumentException(
                    "No available dining table selected.");

            Confirm("Save this restaurant order?", () =>
            {
                long id = orders.Create(
                    Selected(table), lines);

                MessageBox.Show(
                    $"Order #{id} created successfully.",
                    "Maison | Order confirmed");

                f.Close();
            });
        }));

        Btn(footer, "Cancel", () => f.Close());

        layout.Controls.Add(footer,0,2);
        layout.SetColumnSpan(footer,2);

        search.TextChanged += (_,_) =>
            Safe(RefreshMenu);

        menuGrid.CellDoubleClick += (_,e) =>
        {
            if (e.RowIndex >= 0)
                Safe(AddItem);
        };

        f.FormClosing += (_,e) =>
        {
            if (lines.Count > 0 &&
                e.CloseReason == CloseReason.UserClosing)
            {
                // Orders are persisted only by Save Order.
            }
        };

        f.Controls.Add(layout);

        RefreshMenu();
        RefreshBasket();

        f.ShowDialog(this);
    }
    void UsersPage()
    {
        AdminOnly();var p=Page("Staff accounts","Administrator-only access management.");var grid=Theme.Grid();var bar=Bar();var auth=new AuthService(db);
        void Refresh()=>grid.DataSource=db.Query("SELECT Id,Username,Role FROM Users ORDER BY Username");Refresh();
        Btn(bar,"Add account",()=>Safe(()=>{AdminOnly();var username=new TextBox();var password=new TextBox{UseSystemPasswordChar=true};var role=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};role.Items.AddRange(new object[]{"Staff","Admin"});role.SelectedIndex=0;if(!Editor.Show("New account",("Username",username),("Password (10+ chars)",password),("Role",role)))return;auth.AddUser(username.Text,password.Text,role.Text);Refresh();}));
        Btn(bar,"Change role",()=>Safe(()=>{AdminOnly();long id=Id(grid);if(id==user.Id)throw new ArgumentException("You cannot change your own role.");var role=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};role.Items.AddRange(new object[]{"Staff","Admin"});role.SelectedItem=Cell(grid,"Role");if(Editor.Show("Change role",("Role",role))){db.Execute("UPDATE Users SET Role=$r WHERE Id=$id",("$r",role.Text),("$id",id));Refresh();}}));
        Btn(bar,"Delete account",()=>Safe(()=>{AdminOnly();long id=Id(grid);if(id==user.Id)throw new ArgumentException("You cannot delete your own account.");Confirm("Delete unused staff account?",()=>{db.Execute("DELETE FROM Users WHERE Id=$id",("$id",id));Refresh();});}));p.Controls.Add(WithBar(grid,bar),0,1);
    }
    void ReportsPage()
    {
        var p=Page("Sales reports","Paid orders grouped by order date and best-selling dishes.");var grid=Theme.Grid();var bar=Bar();var start=new DateTimePicker{Format=DateTimePickerFormat.Short,Value=DateTime.Today.AddDays(-30),Width=120};var end=new DateTimePicker{Format=DateTimePickerFormat.Short,Value=DateTime.Today,Width=120};var type=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=150};type.Items.AddRange(new object[]{"Daily sales","Best sellers"});type.SelectedIndex=0;DataTable report=new();
        void Refresh(){if(start.Value.Date>end.Value.Date)throw new ArgumentException("Start date must be before end date.");string sql=type.SelectedIndex==0?"SELECT date(o.CreatedAt) AS OrderDate,COUNT(DISTINCT o.Id) AS Orders,SUM(i.Quantity) AS Items,SUM(i.Quantity*i.UnitPriceCents)/100.0 AS Revenue FROM Orders o JOIN OrderItems i ON i.OrderId=o.Id WHERE o.Status='Paid' AND date(o.CreatedAt) BETWEEN $a AND $b GROUP BY date(o.CreatedAt) ORDER BY OrderDate":"SELECT m.Name AS Dish,SUM(i.Quantity) AS Units,SUM(i.Quantity*i.UnitPriceCents)/100.0 AS Revenue FROM Orders o JOIN OrderItems i ON i.OrderId=o.Id JOIN MenuItems m ON m.Id=i.MenuItemId WHERE o.Status='Paid' AND date(o.CreatedAt) BETWEEN $a AND $b GROUP BY m.Id ORDER BY Units DESC";report=db.Query(sql,("$a",start.Value.ToString("yyyy-MM-dd")),("$b",end.Value.ToString("yyyy-MM-dd")));grid.DataSource=report;}
        bar.Controls.Add(start);bar.Controls.Add(end);bar.Controls.Add(type);Btn(bar,"Run report",()=>Safe(Refresh));Btn(bar,"Export CSV",()=>Safe(()=>{Refresh();using var save=new SaveFileDialog{Filter="CSV files|*.csv",FileName="maison-sales.csv"};if(save.ShowDialog()!=DialogResult.OK)return;string Csv(object value){string s=Convert.ToString(value,CultureInfo.InvariantCulture)??"";if(s.Length>0&&"=+-@\t\r\n".Contains(s[0]))s="'"+s;return "\""+s.Replace("\"","\"\"")+"\"";}var sb=new StringBuilder();sb.AppendLine(string.Join(",",report.Columns.Cast<DataColumn>().Select(c=>Csv(c.ColumnName))));foreach(DataRow r in report.Rows)sb.AppendLine(string.Join(",",r.ItemArray.Select(v=>Csv(v!))));File.WriteAllText(save.FileName,sb.ToString(),new UTF8Encoding(true));MessageBox.Show("CSV exported.");}));Refresh();p.Controls.Add(WithBar(grid,bar,86),0,1);
    }
}

public static class Editor
{
    public static bool Show(string title,params (string Label,Control Input)[] fields)
    {
        using var f=new Form{Text=title,StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(420,fields.Length*72+80),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,Font=new Font("Segoe UI",10),BackColor=Theme.Cream};
        var panel=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(20)};
        foreach(var (label,input) in fields){panel.Controls.Add(new Label{Text=label,AutoSize=true});input.Width=350;input.Margin=new Padding(3,3,3,10);panel.Controls.Add(input);}
        var save=Theme.Button("Save",()=>{f.DialogResult=DialogResult.OK;f.Close();});panel.Controls.Add(save);f.AcceptButton=save;f.Controls.Add(panel);
        bool result=f.ShowDialog()==DialogResult.OK;
        // Detach fields so callers can read their values after the dialog is disposed.
        foreach(var (_,input) in fields)panel.Controls.Remove(input);
        return result;
    }
}

