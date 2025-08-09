namespace TaskMVC
{
    public class Doctor
    {
        public Doctor(int id, string name, string img, string specilaization)
        {
            Id = id;
            Name = name;
            Img = img;
            Specilaization = specilaization;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Img { get; set; }
        public string Specilaization { get; set; }

    }
}
