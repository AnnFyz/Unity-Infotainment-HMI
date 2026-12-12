namespace HMI.Models
{
    public enum NavigationArea
    {
        MainMenu,
        ContentGrid,
        DetailView
    }

    public class NavigationModel
    {
        public NavigationArea CurrentArea { get; set; }
            = NavigationArea.MainMenu;

        public int ActiveTabIndex { get; set; }

        public int FocusedTabIndex { get; set; }

        public int FocusedCellIndex { get; set; }
    }
}