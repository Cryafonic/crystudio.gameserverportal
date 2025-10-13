namespace crystudio.gameserverportal.Models
{
    public class Container
    {
        public string Image { get; set; }
        public string Tag { get; set; }
        public string Name { get; set; }
        public int[] Ports { get; set; }
        public string[] EnvironmentParams { get; set; }
    }
}
