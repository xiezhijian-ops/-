using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Entities
{
    public class ValidateModelBase:BindableBase,IDataErrorInfo
    {
        [NotMapped]
        public Dictionary<string, string> dataErrors = new Dictionary<string, string>();

        private bool _IsValidated;


        [NotMapped]
        public bool IsValidated
        {
            get { return _IsValidated; }
            set { _IsValidated = value; RaisePropertyChanged(); }
        }

        public string this[string columnName]
        {
            get
            {
                ValidationContext vc = new ValidationContext(this,null,null)
                {
                    MemberName = columnName
                };
                var res = new List<ValidationResult>();
                var result = Validator.TryValidateProperty(this.GetType().GetProperty(columnName).GetValue(this,null), vc, res);
                if (res.Count > 0)
                {
                    string errorInfo = string.Join(Environment.NewLine, res.Select(r => r.ErrorMessage).ToArray());
                    AddError(dataErrors,columnName, errorInfo);
                    return errorInfo;
                }
                RemoveError(dataErrors, columnName);
                return null;
            }
        }

        private void RemoveError(Dictionary<string, string> dataErrors, string columnName)
        {
            dataErrors.Remove(columnName);
            IsValidated=!dataErrors.Any();
        }

        private void AddError(Dictionary<string, string> dataErrors, string columnName, string errorInfo)
        {
            if(!dataErrors.ContainsKey(columnName))
            {
                dataErrors.Add(columnName, errorInfo);
                IsValidated = !dataErrors.Any();
            }
            
        }
        [NotMapped]
        public string Error { get;set; }

        private bool isFormValid;

        [NotMapped]
        public bool IsFormValid
        {
            get { return isFormValid; }
            set { isFormValid = value; RaisePropertyChanged(); }
        }
    }
}

