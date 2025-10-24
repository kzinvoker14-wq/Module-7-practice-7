using System;
using System.Collections.Generic;

namespace PatternsLab
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }

    public class Light
    {
        public void On() { Console.WriteLine("Свет включен."); }
        public void Off() { Console.WriteLine("Свет выключен."); }
    }

    public class TV
    {
        public void On() { Console.WriteLine("Телевизор включен."); }
        public void Off() { Console.WriteLine("Телевизор выключен."); }
    }

    public class AirConditioner
    {
        public void On() { Console.WriteLine("Кондиционер запущен."); }
        public void Off() { Console.WriteLine("Кондиционер выключен."); }
    }

    public class LightOnCommand : ICommand
    {
        private Light light;
        public LightOnCommand(Light l) { light = l; }
        public void Execute() { light.On(); }
        public void Undo() { light.Off(); }
    }

    public class LightOffCommand : ICommand
    {
        private Light light;
        public LightOffCommand(Light l) { light = l; }
        public void Execute() { light.Off(); }
        public void Undo() { light.On(); }
    }


    public class TVOnCommand : ICommand
    {
        private TV tv;
        public TVOnCommand(TV t) { tv = t; }
        public void Execute() { tv.On(); }
        public void Undo() { tv.Off(); }
    }

    public class TVOffCommand : ICommand
    {
        private TV tv;
        public TVOffCommand(TV t) { tv = t; }
        public void Execute() { tv.Off(); }
        public void Undo() { tv.On(); }
    }

    public class ACOnCommand : ICommand
    {
        private AirConditioner ac;
        public ACOnCommand(AirConditioner a) { ac = a; }
        public void Execute() { ac.On(); }
        public void Undo() { ac.Off(); }
    }

    public class ACOffCommand : ICommand
    {
        private AirConditioner ac;
        public ACOffCommand(AirConditioner a) { ac = a; }
        public void Execute() { ac.Off(); }
        public void Undo() { ac.On(); }
    }

    public class MacroCommand : ICommand
    {
        private List<ICommand> commands;
        public MacroCommand(List<ICommand> cmds) { commands = cmds; }
        public void Execute()
        {
            foreach (var c in commands) c.Execute();
        }
        public void Undo()
        {
            foreach (var c in commands) c.Undo();
        }
    }

    public class RemoteControl
    {
        private ICommand onCommand;
        private ICommand offCommand;
        private ICommand lastCommand;

        public void SetCommands(ICommand on, ICommand off)
        {
            onCommand = on;
            offCommand = off;
        }

        public void PressOn()
        {
            if (onCommand == null) { Console.WriteLine("Нет команды для включения."); return; }
            onCommand.Execute();
            lastCommand = onCommand;
        }

        public void PressOff()
        {
            if (offCommand == null) { Console.WriteLine("Нет команды для выключения."); return; }
            offCommand.Execute();
            lastCommand = offCommand;
        }

        public void PressUndo()
        {
            if (lastCommand == null) { Console.WriteLine("Нечего отменять."); return; }
            lastCommand.Undo();
        }
    }

    public abstract class ReportGenerator
    {
        public void GenerateReport()
        {
            LoadData();
            FormatData();
            SaveReport();
            if (NeedSend())
                SendReport();
            Console.WriteLine("Отчет готов.\n");
        }

        protected abstract void LoadData();
        protected abstract void FormatData();
        protected abstract void SaveReport();

        protected virtual bool NeedSend() { return false; }
        protected virtual void SendReport() { Console.WriteLine("Отправка отчета по почте..."); }
    }

    public class PdfReport : ReportGenerator
    {
        protected override void LoadData() { Console.WriteLine("Загрузка данных для PDF..."); }
        protected override void FormatData() { Console.WriteLine("Форматирование PDF..."); }
        protected override void SaveReport() { Console.WriteLine("Сохранение PDF отчета."); }
    }

    public class ExcelReport : ReportGenerator
    {
        protected override void LoadData() { Console.WriteLine("Загрузка данных Excel..."); }
        protected override void FormatData() { Console.WriteLine("Форматирование таблицы Excel..."); }
        protected override void SaveReport() { Console.WriteLine("Сохранение Excel отчета."); }
        protected override bool NeedSend() { return true; }
    }

    public class HtmlReport : ReportGenerator
    {
        protected override void LoadData() { Console.WriteLine("Подготовка данных HTML..."); }
        protected override void FormatData() { Console.WriteLine("Создание структуры HTML..."); }
        protected override void SaveReport() { Console.WriteLine("Сохранение HTML отчета."); }
    }

    public interface IMediator
    {
        void SendMessage(string msg, User user);
        void AddUser(User user);
    }

    public class ChatMediator : IMediator
    {
        private List<User> users = new List<User>();

        public void AddUser(User user)
        {
            users.Add(user);
            Console.WriteLine($"{user.Name} вошел в чат.");
        }

        public void SendMessage(string msg, User sender)
        {
            foreach (var u in users)
            {
                if (u != sender)
                    u.Receive(msg, sender.Name);
            }
        }
    }

    public class User
    {
        public string Name { get; set; }
        private IMediator mediator;

        public User(IMediator med, string name)
        {
            mediator = med;
            Name = name;
        }

        public void Send(string msg)
        {
            Console.WriteLine($"{Name} отправил сообщение: {msg}");
            mediator.SendMessage(msg, this);
        }

        public void Receive(string msg, string from)
        {
            Console.WriteLine($"{Name} получил сообщение от {from}: {msg}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" ПАТТЕРН КОМАНДА ");
            DemoCommand();

            Console.WriteLine("\n ПАТТЕРН ШАБЛОННЫЙ МЕТОД");
            DemoTemplate();

            Console.WriteLine("\n ПАТТЕРН ПОСРЕДНИК");
            DemoMediator();
        }

        static void DemoCommand()
        {
            Light light = new Light();
            TV tv = new TV();
            AirConditioner ac = new AirConditioner();

            RemoteControl remote = new RemoteControl();

            ICommand lightOn = new LightOnCommand(light);
            ICommand lightOff = new LightOffCommand(light);
            ICommand tvOn = new TVOnCommand(tv);
            ICommand tvOff = new TVOffCommand(tv);
            ICommand acOn = new ACOnCommand(ac);
            ICommand acOff = new ACOffCommand(ac);

            remote.SetCommands(lightOn, lightOff);
            remote.PressOn();
            remote.PressOff();
            remote.PressUndo();

            remote.SetCommands(tvOn, tvOff);
            remote.PressOn();
            remote.PressOff();

            List<ICommand> allOn = new List<ICommand>() { lightOn, tvOn, acOn };
            ICommand macro = new MacroCommand(allOn);
            Console.WriteLine("Выполняем макрокоманду:");
            macro.Execute();
            Console.WriteLine("Отмена макрокоманды:");
            macro.Undo();
        }

        static void DemoTemplate()
        {
            ReportGenerator pdf = new PdfReport();
            pdf.GenerateReport();

            ReportGenerator excel = new ExcelReport();
            excel.GenerateReport();

            ReportGenerator html = new HtmlReport();
            html.GenerateReport();
        }

        static void DemoMediator()
        {
            ChatMediator chat = new ChatMediator();

            User u1 = new User(chat, "Илья");
            User u2 = new User(chat, "Маша");
            User u3 = new User(chat, "Ваня");

            chat.AddUser(u1);
            chat.AddUser(u2);
            chat.AddUser(u3);

            u1.Send("Всем привет!");
            u2.Send("Привет, Илья!");
            u3.Send("Как дела?");
        }
    }
}
