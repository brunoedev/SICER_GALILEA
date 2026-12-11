namespace SICER.EXT.TONOTICE.Libreria.Models
{
    public class ParamModel
    {
        public ParamModel(string name, string value)
        {
            this.name = name;
            this.value = value;
        }
        public string name { get; set; }
        public string value { get; set; }
    }
}
