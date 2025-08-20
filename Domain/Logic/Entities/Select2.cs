namespace Domain.Logic.Entities
{
    using System;

    public class Select2
    {
        public Select2() {}
        public Select2(object id, object text)
        {
            this.id = id;
            this.text = text;
        }
        public object id { get; set; }
        public object text { get; set; }

        public bool Equals(Select2 other)
        {
            return id.Equals(other.id) && text.Equals(other.text);
        }

        public override string ToString()
        {
            return Convert.ToString(id) + " - " + Convert.ToString(text);
        }
    }
}
