using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace OtusReflection
{
	public class Serializator
	{
		public string SerializeToCsv(object obj)
		{
			if (obj == null) throw new ArgumentNullException(nameof(obj));

			var type = obj.GetType();
			var fields = type.GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			var properties = type.GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);

			var members = new List<(string Name, object Value)>();

			foreach (var field in fields)
			{
				members.Add((field.Name, field.GetValue(obj)));
			}
			foreach (var property in properties)
			{
				members.Add((property.Name, property.GetValue(obj)));
			}

			var header = string.Join(",", members.Select(m => m.Name));

			string Escape(object value)
			{
				if (value == null) return "";
				var s = value.ToString();
				if (s.Contains('"')) s = s.Replace("\"", "\"\"");
				if (s.Contains(",") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r"))
					s = $"\"{s}\"";
				return s;
			}
			var row = string.Join(",", members.Select(m => Escape(m.Value)));

			return $"{header}\n{row}";
		}

		public T DeserializeFromCsv<T>(string csv) where T : new()
		{
			if (string.IsNullOrWhiteSpace(csv)) throw new ArgumentNullException(nameof(csv));

			var lines = csv.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

			if (lines.Length < 2) throw new FormatException("CSV должен иметь как минимум 2 строки - заголовок и данные");

			var headers = lines[0].Split(',');
			var values = ParseCsvLine(lines[1]);

			var type = typeof(T);
			var fields = type.GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			var properties = type.GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);

			var obj = new T();

			for (int i = 0; i < headers.Length; i++)
			{
				var name = headers[i];
				var value = values.Length > i ? values[i] : null;

				var field = fields.FirstOrDefault(f => f.Name == name);
				if (field != null)
				{
					field.SetValue(obj, ConvertTo(value, field.FieldType));
					continue;
				}
				var property = properties.FirstOrDefault(p => p.Name == name && p.CanWrite);
				if (property != null)
				{
					property.SetValue(obj, ConvertTo(value, property.PropertyType));
				}
			}

			return obj;


			static string[] ParseCsvLine(string line)
			{
				var result = new List<string>();
				var sb = new StringBuilder();
				bool inQuotes = false;
				for (int i = 0; i < line.Length; i++)
				{
					char c = line[i];
					if (inQuotes)
					{
						if (c == '"')
						{
							if (i + 1 < line.Length && line[i + 1] == '"')
							{
								sb.Append('"');
								i++;
							}
							else
							{
								inQuotes = false;
							}
						}
						else
						{
							sb.Append(c);
						}
					}
					else
					{
						if (c == ',')
						{
							result.Add(sb.ToString());
							sb.Clear();
						}
						else if (c == '"')
						{
							inQuotes = true;
						}
						else
						{
							sb.Append(c);
						}
					}
				}
				result.Add(sb.ToString());
				return result.ToArray();
			}

			static object ConvertTo(string value, Type type)
			{
				if (type == typeof(string)) return value;
				if (string.IsNullOrEmpty(value)) return Activator.CreateInstance(type);
				if (type.IsEnum) return Enum.Parse(type, value);
				return Convert.ChangeType(value, type);
			}
		}

		public string SerializeToJson(object obj)
		{
			if (obj == null) throw new ArgumentNullException(nameof(obj));

			JsonSerializerSettings settings = new JsonSerializerSettings
			{
				ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver
				{
					DefaultMembersSearchFlags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
				},
				Formatting = Formatting.Indented
			};
			return JsonConvert.SerializeObject(obj, Formatting.Indented, settings);
		}

		public T DeserializeFromJson<T>(string json) where T : new()
		{
			if (string.IsNullOrWhiteSpace(json)) throw new ArgumentNullException(nameof(json));

			JsonSerializerSettings settings = new JsonSerializerSettings
			{
				ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver
				{
					DefaultMembersSearchFlags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
				},
				Formatting = Formatting.Indented
			};
			return JsonConvert.DeserializeObject<T>(json, settings) ?? new T();
		}
	}

	public class F 
	{ 
		int i1, i2, i3, i4, i5;

		public int pi1, pi2;

		string s1 { get; set; }
		string s2 { get; set; }
		string s3 { get; set; }
		string s4 { get; set; }
		string s5 { get; set; }

		public string ps1 { get; set; }
		public string ps2 { get; set; }

		public F Get() => new F() 
		{ 
			i1 = 1, 
			i2 = 2, 
			i3 = 3, 
			i4 = 4, 
			i5 = 5,
			s1 = "1",
			s2 = "2",
			s3 = "3",
			s4 = "4",
			s5 = "5",
			pi1 = 1,
			pi2 = 2,
			ps1 = "1",
			ps2 = "2"
		};

		public override bool Equals(object? obj)
		{
			if (ReferenceEquals(this, obj)) return true;
			if (obj is null || obj.GetType() != GetType()) return false;

			var type = GetType();

			var fields = type.GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			foreach (var field in fields)
			{
				var thisValue = field.GetValue(this);
				var otherValue = field.GetValue(obj);
				if (!object.Equals(thisValue, otherValue))
					return false;
			}

			var properties = type.GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			foreach (var property in properties)
			{
				if (property.GetIndexParameters().Length > 0 || property.GetMethod == null)
					continue;
				var thisValue = property.GetValue(this);
				var otherValue = property.GetValue(obj);
				if (!object.Equals(thisValue, otherValue))
					return false;
			}

			return true;
		}

	}
}
