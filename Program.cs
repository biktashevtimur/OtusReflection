using System.Diagnostics;
using System.Text;

namespace OtusReflection
{
	internal class Program
	{
		static void Main(string[] args)
		{
			var serializator = new Serializator();
			F example1 = new F().Get();

			Console.WriteLine("Сериализуемый класс: class F { int i1, i2, i3, i4, i5;}");

			Stopwatch stopwatch = new Stopwatch();
			StringBuilder sb = new StringBuilder();
			
			stopwatch.Start();
			for (int i = 0; i < 1000; i++)
			{
				sb.Append(serializator.SerializeToCsv(example1));
			}
			stopwatch.Stop();

			Console.WriteLine($"количество замеров: 1000 итераций");

			Console.WriteLine($"время сериализации: {stopwatch.ElapsedMilliseconds.ToString()}мс");

			stopwatch.Restart();
			Console.WriteLine($"код сериализации-десериализации: {sb.ToString()}");
			stopwatch.Stop();

			Console.WriteLine($"время вывода текста в консоль: {stopwatch.ElapsedMilliseconds.ToString()}мс");

			Console.WriteLine($"мой рефлекшен:");

			stopwatch.Restart();
			string serializedF = serializator.SerializeToCsv(example1);
			stopwatch.Stop();
			Console.WriteLine($"Время на сериализацию = {stopwatch.ElapsedMilliseconds.ToString()}мс");

			stopwatch.Restart();
			F deserializedF = serializator.DeserializeFromCsv<F>(serializedF);
			stopwatch.Stop();

			Console.WriteLine($"Время на десериализацию = {stopwatch.ElapsedMilliseconds.ToString()}мс");

			Console.WriteLine($"Объекты получились идентичными? - { (example1.Equals(deserializedF) ? "Да" : "Нет") } ") ;


			Console.WriteLine($"стандартный механизм (NewtonsoftJson):");

			stopwatch.Restart();
			string serializedJson = serializator.SerializeToJson(example1);
			stopwatch.Stop();
			Console.WriteLine($"Время на сериализацию = {stopwatch.ElapsedMilliseconds.ToString()}мс");

			stopwatch.Restart();
			F deserializedJson = serializator.DeserializeFromJson<F>(serializedJson);
			stopwatch.Stop();

			Console.WriteLine($"Время на десериализацию = {stopwatch.ElapsedMilliseconds.ToString()}мс");

		}
	}
}
