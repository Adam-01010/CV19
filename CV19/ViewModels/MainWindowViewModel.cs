using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CV19.ViewModels.Base; 

namespace CV19.ViewModels
{
    internal class MainWindowViewModel : ViewModel
    {
        #region Заголок окна
        private string _Title = "Анализ статистики" ;

        /// <summary>Заголовок окна</summary>
        public string Title
        {
            get => _Title;
            set => Set(ref _Title, value);
            //set
            //{
            //    // 1)
            //    //if (Equals(_Title, value)) return ;
            //    //_Title = value;
            //    //OnPropertyChanged();

            //    // 2)
            //    //Set(ref _Title, value);
            //}
        }
        #endregion 
    }
}
