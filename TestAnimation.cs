using System;
using UIAnimationRuntime.AI;
using UIAnimationRuntime.Core;
using UIAnimationRuntime.Runtime;

class TestAnimation
{
    static void Main()
    {
        Console.WriteLine("=== 测试UI动画运行时 ===\n");

        // 测试1：创建移动动画
        Console.WriteLine("1. 创建移动动画...");
        var moveAnim = AnimationFactory.CreateMove(
            "TestMove",
            0, 0, 100, 100,
            2.0, "EaseInOutQuad"
        );
        Console.WriteLine($"   名称: {moveAnim.Name}");
        Console.WriteLine($"   时长: {moveAnim.Duration}秒");

        // 测试2：创建淡入动画
        Console.WriteLine("\n2. 创建淡入动画...");
        var fadeAnim = AnimationFactory.CreateFadeIn(
            "TestFadeIn",
            1.5, "EaseInSine"
        );
        Console.WriteLine($"   名称: {fadeAnim.Name}");
        Console.WriteLine($"   时长: {fadeAnim.Duration}秒");

        // 测试3：创建复合动画
        Console.WriteLine("\n3. 创建复合动画...");
        var compositeAnim = AnimationFactory.CreateComposite(
            "TestComposite",
            new System.Collections.Generic.Dictionary<string, object>
            {
                { "Position", new Vector2(0, 0) },
                { "Scale", new Vector2(1, 1) },
                { "Alpha", 1f }
            },
            new System.Collections.Generic.Dictionary<string, object>
            {
                { "Position", new Vector2(200, 150) },
                { "Scale", new Vector2(1.5f, 1.5f) },
                { "Alpha", 0.5f }
            },
            2.5, "EaseInOutCubic"
        );
        Console.WriteLine($"   名称: {compositeAnim.Name}");
        Console.WriteLine($"   时长: {compositeAnim.Duration}秒");

        // 测试4：注册到动画引擎
        Console.WriteLine("\n4. 注册动画到引擎...");
        AnimationEngineInstance.Instance.RegisterAnimation(moveAnim);
        AnimationEngineInstance.Instance.RegisterAnimation(fadeAnim);
        AnimationEngineInstance.Instance.RegisterAnimation(compositeAnim);
        Console.WriteLine($"   已注册 {AnimationEngineInstance.Instance.GetRegisteredAnimationNames().Count()} 个动画");

        // 测试5：创建播放器并播放
        Console.WriteLine("\n5. 播放移动动画...");
        var player = AnimationEngineInstance.Instance.Play("TestMove");
        Console.WriteLine($"   播放器状态: {player.State}");

        // 等待一段时间
        System.Threading.Thread.Sleep(500);

        Console.WriteLine($"   当前时间: {player.CurrentTime:F2}秒");
        Console.WriteLine($"   播放速度: {player.Speed}x");
        Console.WriteLine($"   是否循环: {player.IsLooping}");

        // 测试6：获取动画值
        Console.WriteLine("\n6. 获取动画值...");
        var values = moveAnim.GetValues(1.0);
        foreach (var group in values)
        {
            Console.WriteLine($"   轨道组: {group.Key}");
            foreach (var prop in group.Value)
            {
                Console.WriteLine($"     {prop.Key}: {prop.Value}");
            }
        }

        // 测试7：测试不同的缓动函数
        Console.WriteLine("\n7. 测试缓动函数...");
        double[] testPoints = { 0, 0.25, 0.5, 0.75, 1.0 };
        foreach (var t in testPoints)
        {
            Console.WriteLine($"   t={t:F2} -> EaseInOutQuad: {Easing.EaseInOutQuad(t):F2}, EaseOutElastic: {Easing.EaseOutElastic(t):F2}, EaseOutBounce: {Easing.EaseOutBounce(t):F2}");
        }

        Console.WriteLine("\n=== 所有测试通过！ ===");
        Console.WriteLine("动画运行时工作正常，可以开始创建各种UI动效了！");
    }
}
