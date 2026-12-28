using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace SharedKernel
{
	public static class EnumExtentionsHelper
	{
		public static string ToDisplay(this Enum value, DisplayProperty property = DisplayProperty.Name)
		{
			try
			{
				if (value == null)
					return "";
				var attribute = value.GetType().GetField(value.ToString()).
					GetCustomAttributes<DisplayAttribute>(false).FirstOrDefault();
				if (attribute == null)
					return value.ToString();
				var propValue = attribute.GetType().GetProperty(property.ToString()).GetValue(attribute, null);
				return propValue.ToString();
			}
			catch (Exception)
			{
				return "مقدار نامعتبر است.";
			}
		}


		public enum DisplayProperty
		{
			Description,
			GroupName,
			Name,
			ShortName,
			Order
		}
	}
}
