using Prism.Commands;
using Prism.Services.Dialogs;
using Prism.Events;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp1.ViewModels.Dialogs
{
    public class MessageViewModel:BindableBase,IDialogAware
    {
        #region IDialogAware实现

        public string Title => "";
        public event Action<IDialogResult>? RequestClose;
        
        public bool CanCloseDialog()
        {
            return true;
        }

        public void OnDialogClosed()
        {

        }

        public void OnDialogOpened(IDialogParameters parameters)
        {
            if (parameters.ContainsKey("Content"))
            {
                Content = parameters.GetValue<string>("Content");
            }
        }
        #endregion
        private string languagePath = Path.Combine(AppContext.BaseDirectory, "Language");

        public MessageViewModel(IEventAggregator aggregator)
        {

        }

        public ICommand SaveCommand
        {
            get => new DelegateCommand(() =>
            {
                // 创建“确认”结果（ButtonResult.OK）
                DialogResult dialogResult = new DialogResult(ButtonResult.OK);
                // 触发关闭事件，将结果传递给调用方
                RequestClose?.Invoke(dialogResult);
            });
        }

        public ICommand CancelCommand
        {
            get => new DelegateCommand(() =>
            {
                // 创建“取消”结果（ButtonResult.Cancel）
                DialogResult dialogResult = new DialogResult(ButtonResult.Cancel);
                // 触发关闭事件，将结果传递给调用方
                RequestClose?.Invoke(dialogResult);
            });
        }

        public string? _content;

        public string? Content
        {
            get {  return _content; }
            set { _content = value; RaisePropertyChanged(); }
        }

    }
}
