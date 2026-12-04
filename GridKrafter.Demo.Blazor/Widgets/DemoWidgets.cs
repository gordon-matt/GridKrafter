namespace GridKrafter.Demo.Blazor.Widgets;

/// <summary>The kinds of widget the demo's catalog offers.</summary>
public static class DemoWidgets
{
    /// <summary>Registers the demo widgets.</summary>
    /// <param name="widgets">The app's registry.</param>
    public static void Register(WidgetRegistry widgets) => widgets
        .Add<StatWidget>("stat", d =>
        {
            d.Name = GridKrafterDemoStrings.Statistic;
            d.Description = GridKrafterDemoStrings.StatisticDescription;
            d.Icon = "trending-up";
            d.W = 3;
            d.H = 2;
            d.MinW = 2;
            d.MinH = 2;
            d.MaxH = 3;
            d.Options =
            [
                WidgetOption.Text("label", GridKrafterDemoStrings.Label, GridKrafterDemoStrings.Revenue),
                WidgetOption.Text("value", GridKrafterDemoStrings.Value, "$48,200"),
                WidgetOption.Number("change", GridKrafterDemoStrings.ChangePercent, 3.2, -100, 100, 0.1),
            ];
        })
        .Add<SalesChart>("sales", d =>
        {
            d.Name = GridKrafterDemoStrings.SalesChart;
            d.Description = GridKrafterDemoStrings.SalesChartDescription;
            d.Icon = "chart";
            d.Color = "blue";
            d.W = 6;
            d.H = 5;
            d.MinW = 3;
            d.MinH = 4;
            d.Options =
            [
                WidgetOption.Select("range", GridKrafterDemoStrings.Range, "week", ("week", GridKrafterDemoStrings.ThisWeek), ("month", GridKrafterDemoStrings.ThisMonth), ("year", GridKrafterDemoStrings.ThisYear)),
                WidgetOption.Switch("orders", GridKrafterDemoStrings.ShowOrders, true),
                WidgetOption.Color("accent", GridKrafterDemoStrings.BarColour, "#3b82f6"),
            ];
        })
        .Add<ServerLoad>("server-load", d =>
        {
            d.Name = GridKrafterDemoStrings.ServerLoad;
            d.Description = GridKrafterDemoStrings.ServerLoadDescription;
            d.Icon = "server";
            d.Color = "green";
            d.W = 4;
            d.H = 4;
            d.MinW = 3;
            d.AutoHeight = true;
            d.Refresh = 5;
        })
        .Add<OrdersTable>("orders", d =>
        {
            d.Name = GridKrafterDemoStrings.RecentOrders;
            d.Description = GridKrafterDemoStrings.RecentOrdersDescription;
            d.Icon = "cart";
            d.W = 8;
            d.H = 6;
            d.MinW = 4;
            d.MinH = 4;
            d.NoPadding = true;
            d.Options = [WidgetOption.Range("pageSize", GridKrafterDemoStrings.RowsPerPage, 5, 3, 10)];
        })
        .Add<TodoList>("todo", d =>
        {
            d.Name = GridKrafterDemoStrings.TodoList;
            d.Description = GridKrafterDemoStrings.TodoListDescription;
            d.Icon = "list";
            d.Color = "orange";
            d.W = 4;
            d.H = 5;
            d.MinW = 3;
            d.MinH = 3;
            d.Options = [WidgetOption.Switch("hideDone", GridKrafterDemoStrings.HideFinished)];
        })
        .Add<ClockWidget>("clock", d =>
        {
            d.Name = GridKrafterDemoStrings.Clock;
            d.Description = GridKrafterDemoStrings.ClockDescription;
            d.Icon = "clock";
            d.W = 3;
            d.H = 2;
            d.MinW = 2;
            d.MinH = 2;
            d.Options =
            [
                WidgetOption.Switch("hour12", GridKrafterDemoStrings.Hour12),
                WidgetOption.Switch("seconds", GridKrafterDemoStrings.ShowSeconds, true),
            ];
        })
        .Add<NotesWidget>("notes", d =>
        {
            d.Name = GridKrafterDemoStrings.Notes;
            d.Description = GridKrafterDemoStrings.NotesDescription;
            d.Icon = "note";
            d.Color = "yellow";
            d.W = 4;
            d.H = 4;
            d.MinW = 2;
            d.MinH = 2;
            d.NoPadding = true;
        })
        .Add<CalendarWidget>("calendar", d =>
        {
            d.Name = GridKrafterDemoStrings.Calendar;
            d.Description = GridKrafterDemoStrings.CalendarDescription;
            d.Icon = "calendar";
            d.W = 4;
            d.H = 5;
            d.MinW = 3;
            d.MinH = 4;
            d.Options = [WidgetOption.Select("firstDay", GridKrafterDemoStrings.WeeksStart, "monday", ("monday", GridKrafterDemoStrings.Monday), ("sunday", GridKrafterDemoStrings.Sunday))];
        })
        .Add<LinksWidget>("links", d =>
        {
            d.Name = GridKrafterDemoStrings.Bookmarks;
            d.Description = GridKrafterDemoStrings.LinksDescription;
            d.Icon = "link";
            d.W = 3;
            d.H = 4;
            d.MinW = 2;
            d.AutoHeight = true;
            d.Options =
            [
                WidgetOption.TextArea("links", GridKrafterDemoStrings.LinksHint,
                    "GridKrafter | https://github.com\nBlazor | https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor\nMDN | https://developer.mozilla.org"),
            ];
        });
}