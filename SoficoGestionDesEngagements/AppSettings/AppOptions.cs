using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SoficoGestionDesEngagements.Models;
using Microsoft.Extensions.Configuration;

namespace SoficoGestionDesEngagements.AppSettings
{
    public class AppOptions
    {
        // Propriétés de la section "App"
      
        public bool External { get; set; }
        public string BobDirectory { get; set; }
        public string BobCompany { get; set; }
        public string AdDomain { get; set; }
        public string AdGroupName { get; set; }
        
        public void ConfigureAppOptions(IConfiguration configuration)
        {
            configuration.GetSection("App").Bind(this);
        }

        public void UpdateFromKeyValues(List<KeyValue_D4L> keyValuePairs)
        {        
            //Globalement : parcours k-v, pour chaque k je prends le datatype afin de convertir et maj
            foreach (var keyValue in keyValuePairs)
            {
                var property = typeof(AppOptions).GetProperty(keyValue.Key);
                if (property != null)
                {
                    try
                    {
                        object convertedValue = ConvertValue(keyValue.Value, property.PropertyType);
                        property.SetValue(this, convertedValue);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error converting key '{keyValue.Key}': {ex.Message}");
                        throw;
                    }
                }
            }   
        }

        private object ConvertValue(object value, Type targetType)
        {
            if (value == null)
            {
                return null;
            }

            if (targetType == typeof(double))
            {
                string valueStr = value.ToString().Replace(',', '.'); // Normalisation a cause du datagrid 
                if (double.TryParse(valueStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
                {
                    return result;
                }
                throw new FormatException("Incorrect double format.");
            }

            // defaut 
            return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
        }

        public List<KeyValue_D4L> ToKeyValueList()
        {
            var keyValuePairs = new List<KeyValue_D4L>();
            var properties = typeof(AppOptions).GetProperties();
            foreach (var prop in properties)
            {
                var key = prop.Name;
                var value = prop.GetValue(this);
                keyValuePairs.Add(new KeyValue_D4L { Key = key, Value = value });
            }
            return keyValuePairs;
        }
    }
}
