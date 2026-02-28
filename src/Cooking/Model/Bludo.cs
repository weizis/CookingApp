using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cooking.Domain;
using Cooking.DbService;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Cooking.Model
{
    public class Bludo : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string BludoName { get; set; }
        public string Category { get; set; }
        public string Basic { get; set; }
        public int BaseId { get; set; }
        public int Weight { get; set; }
        string image;
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if(PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
        public string ImageWithPath
        {
            get
            {
                string imagePath = new ImageWorker().ImagePath(image);
                return imagePath;
            }
            set
            {
                image = value;
                OnPropertyChanged("ImageWithPath");
            }
        }
        public bool IsHeavy
        {
            get => Weight > 200;
        }

        public Bludo() { }

        public Bludo(int id, string bludoName, string category, string basic, int weight, string image)
        {
            Id = id;
            BludoName = bludoName;
            Category = category;
            Basic = basic;
            Weight = weight;
            this.image = image;
        }
    }
}