using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class ГенераторПапокИКлассов : MonoBehaviour
{


    [MenuItem("Инструменты/Создать папки и классы способностей")]
    public static void Создать()
    {
    
        string basePath = @"D:\1\Assets\my\скрипты\классы\Способности\";

        List<string> перечень_способности = new List<string>
        {
            "Ангельское радио",
            "Бессмертие",
            "Биокинез",
            "Вездесущность",
            "Воскрешение",
            "Восприимчивость к сверхъестественному",
            "Всеведение",
            "Всемогущество",
            "Вызов_Изгнание",
            "Гидрокинез",
            "Заключение_сделок",
            "Иммунитет",
            "Искривление_реальности",
            "Исцеление",
            "Исцеление_демона",
            "Контроль_над_призраками",
            "Левитация",
            "Магия",
            "Манипуляции_погодой",
            "Материализация_тела",
            "Ментальные_манипуляции",
            "Мимикрия_голоса",
            "Невидимость",
            "Некромантия",
            "Неосязаемость",
            "Неуязвимость",
            "Одержимость",
            "Перевоплощение",
            "Пирокинез",
            "Поглощение_души",
            "Поглощение_призрака",
            "Подавление_способностей",
            "Предвидение",
            "Призрачная_болезнь",
            "Разрушение",
            "Регенерация",
            "Сверхсила",
            "Сверхскорость",
            "Создание_образов",
            "Телекинез",
            "Телекинетический_экзорцизм",
            "Телепатия",
            "Телепортация",
            "Термокинез",
            "Терракинез",
            "Умерщвление",
            "Уникальные_способности",
            "Фотокинез",
            "Хронокинез",
            "Чтение_души",
            "Экзорцизм",
            "Электрокинез",
            "Эмпатия"
        };

        foreach (string имя in перечень_способности)
        {
            // Имя папки и класса
            string safeName = имя.Replace(" ", "_").Replace("/", "_");
            string folderPath = Path.Combine(basePath, safeName);

            // Создать папку
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            // Имя файла
            string filePath = Path.Combine(folderPath, safeName + ".cs");

            // Имя переменной в нижнем регистре
            string varName = safeName.ToLower();

            // Содержимое класса
            string content =
$@"using System.Collections.Generic;
using UnityEngine;

public class {safeName} : MonoBehaviour
{{
    public List<string> {varName} = new List<string>
    {{
    }};
}}";

            File.WriteAllText(filePath, content);
        }

        AssetDatabase.Refresh();
        Debug.Log("Папки и классы успешно созданы!");
    }
}
