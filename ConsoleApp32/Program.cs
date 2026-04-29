using System;

public class TVSystem
{
    public void TurnOn()
    {
        Console.WriteLine("[TV] Телевизор включён");
    }

    public void SetInput(string source)
    {
        Console.WriteLine($"[TV] Вход переключён на {source}");
    }

    public void TurnOff()
    {
        Console.WriteLine("[TV] Телевизор выключен");
    }
}

public class AudioSystem
{
    public void SetVolume(int level)
    {
        Console.WriteLine($"[Audio] Громкость установлена на {level}%");
    }

    public void EnableSurroundSound()
    {
        Console.WriteLine("[Audio] Объёмный звук включён");
    }
}
public class LightingControl
{
    public void DimLights(int percentage)
    {
        Console.WriteLine($"[Lighting] Свет приглушён до {percentage}%");
    }

    public void TurnOffLights()
    {
        Console.WriteLine("[Lighting] Свет выключен");
    }

    public void TurnOnLights()
    {
        Console.WriteLine("[Lighting] Свет включён");
    }
}

public class SubscriptionService
{
    private bool _hasActiveSubscription = true;

    public bool CheckSubscription()
    {
        Console.WriteLine($"[Subscription] Проверка подписки: {(_hasActiveSubscription ? "активна" : "неактивна")}");
        return _hasActiveSubscription;
    }

    public void ActivateTrial()
    {
        _hasActiveSubscription = true;
        Console.WriteLine("[Subscription] Активирована пробная подписка");
    }

    public string GetStreamingUrl()
    {
        return "https://streaming.service.com/movie/123";
    }
}

public class SmartHomeFacade
{
    private readonly TVSystem _tv;
    private readonly AudioSystem _audio;
    private readonly LightingControl _lights;
    private readonly SubscriptionService _subscription;

    public SmartHomeFacade(
        TVSystem tv,
        AudioSystem audio,
        LightingControl lights,
        SubscriptionService subscription)
    {
        _tv = tv;
        _audio = audio;
        _lights = lights;
        _subscription = subscription;
    }

    public bool WatchMovie()
    {
        Console.WriteLine("\n=== Запуск режима «Фильм» ===\n");

        if (!_subscription.CheckSubscription())
        {
            Console.WriteLine("Ошибка: Нет активной подписки на стриминг!");
            _subscription.ActivateTrial();
            if (!_subscription.CheckSubscription())
            {
                return false;
            }
        }

        _tv.TurnOn();

        _tv.SetInput("HDMI 1 - Streaming");

        _audio.SetVolume(65);
        _audio.EnableSurroundSound();

        _lights.DimLights(20);

        string streamUrl = _subscription.GetStreamingUrl();
        Console.WriteLine($"[Facade] Запуск стрима с URL: {streamUrl}");

        Console.WriteLine("\n=== Фильм запущен! Приятного просмотра ===\n");
        return true;
    }

    public void EndMovie()
    {
        Console.WriteLine("\n=== Завершение режима «Фильм» ===\n");

        _tv.TurnOff();
        _lights.TurnOnLights();
        _audio.SetVolume(30);

        Console.WriteLine("Режим фильма выключен\n");
    }
}

class ProgramTask3
{
    static void Main()
    {
        var tv = new TVSystem();
        var audio = new AudioSystem();
        var lights = new LightingControl();
        var subscription = new SubscriptionService();

        var smartHome = new SmartHomeFacade(tv, audio, lights, subscription);

        smartHome.WatchMovie();

        System.Threading.Thread.Sleep(2000);

        smartHome.EndMovie();

        Console.WriteLine("\n--- Сценарий без подписки ---");
        var noSubscription = new SubscriptionService();
        var noSubHome = new SmartHomeFacade(tv, audio, lights, noSubscription);
        noSubHome.WatchMovie();
    }
}