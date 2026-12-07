using System.ComponentModel;

namespace TCRSaveEditor.Models
{
    public class Resource : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private int _count;
        public long CountValueOffset { get; set; }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); OnPropertyChanged(nameof(DisplayName)); }
        }

        /// <summary>列表中显示用：英文名 — 中文名</summary>
        public string DisplayName => ResourceNames.ToDisplay(_name);

        public int Count
        {
            get => _count;
            set { _count = value; OnPropertyChanged(nameof(Count)); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}