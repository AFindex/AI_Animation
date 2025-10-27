# 快速开始指南

欢迎使用UI动画运行时框架！这个指南将帮助您快速上手并创建您的第一个动画。

## 📋 先决条件

- .NET 6.0 SDK或更高版本
- Visual Studio 2022或VS Code（可选）
- Unity 2021.3或更高版本（如果使用Unity集成）

## 🏗️ 项目结构概览

```
UIAnimationRuntime/
├── UIAnimationRuntime/       # 核心运行时库
├── UnityIntegration/         # Unity集成
├── PreviewTool.Web/          # 浏览器预览工具 (Blazor WASM)
├── Examples/                 # 示例代码
└── Documentation/           # 文档
```

## 🚀 5分钟快速上手

### 步骤1：创建控制台项目

```bash
dotnet new console -n MyAnimationProject
cd MyAnimationProject
dotnet add reference ..\UIAnimationRuntime\UIAnimationRuntime.csproj
```

### 步骤2：编写第一个动画

创建一个名为`Program.cs`的文件：

```csharp
using System;
using UIAnimationRuntime.AI;
using UIAnimationRuntime.Runtime;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("开始播放动画...");

        // 1. 创建移动动画
        var animation = AnimationFactory.CreateMove(
            "MyFirstAnimation",
            0, 0,           // 起始位置 (0, 0)
            200, 100,       // 结束位置 (200, 100)
            3.0,            // 持续时间 3秒
            "EaseInOutQuad" // 使用EaseInOutQuad缓动
        );

        // 2. 注册到动画引擎
        AnimationEngineInstance.Instance.RegisterAnimation(animation);

        // 3. 播放动画
        var player = AnimationEngineInstance.Instance.Play("MyFirstAnimation");

        // 4. 等待动画完成
        System.Threading.Thread.Sleep(3100);

        Console.WriteLine("动画播放完成！");
    }
}
```

### 步骤3：运行项目

```bash
dotnet run
```

您应该看到控制台输出动画播放信息。

## 🎨 创建更复杂的动画

### 示例1：组合动画（位置+缩放+透明度）

```csharp
var animation = AnimationFactory.CreateComposite(
    "ComplexAnimation",
    // 起始状态
    new System.Collections.Generic.Dictionary<string, object>
    {
        { "Position", new Vector2(0, 0) },
        { "Scale", new Vector2(1, 1) },
        { "Alpha", 1f }
    },
    // 结束状态
    new System.Collections.Generic.Dictionary<string, object>
    {
        { "Position", new Vector2(300, 200) },
        { "Scale", new Vector2(2, 2) },
        { "Alpha", 0.5f }
    },
    4.0,                    // 持续时间4秒
    "EaseInOutCubic"       // 使用Cubic缓动
);
```

### 示例2：使用组件创建序列动画

```csharp
// 创建位置动画
var moveAnim = new PositionAnimation(
    new Vector2(0, 0),
    new Vector2(100, 0),
    1.5,
    Easing.EaseInOutQuad
);

// 创建缩放动画
var scaleAnim = new ScaleAnimation(
    new Vector2(1, 1),
    new Vector2(1.5f, 1.5f),
    1.0,
    Easing.EaseOutElastic
);

// 创建淡出动画
var fadeAnim = new FadeAnimation(
    1.0f,
    0.0f,
    1.0,
    Easing.EaseOutSine
);

// 组合成序列
var sequence = CompositeAnimation.CreateSequence(
    "SequenceAnimation",
    moveAnim,   // 首先移动
    scaleAnim,  // 然后缩放
    fadeAnim    // 最后淡出
);

var trackGroup = sequence.CreateTrackGroup();
```

### 示例3：创建特殊效果

#### 弹跳球
```csharp
var bounceAnim = AnimationFactory.CreateBounce(
    "BouncingBall",
    0, 100,          // 起始位置
    150,             // 弹跳高度
    3.0,             // 持续时间
    4                // 弹跳次数
);
```

#### 脉冲效果
```csharp
var pulseAnim = AnimationFactory.CreatePulse(
    "PulseEffect",
    1.0f,            // 起始缩放
    1.8f,            // 峰值缩放
    0.8              // 持续时间
);
```

#### 波形动画
```csharp
var waveAnim = AnimationFactory.CreateWave(
    "WaveScale",
    "Scale",         // 动画属性
    0.5f,            // 振幅
    2.0,             // 持续时间
    3.0f             // 频率
);
```

## 🧩 运行示例项目

### 运行控制台示例

```bash
cd Examples
dotnet run
```

这将运行预制的示例，展示各种动画效果。

### 运行预览工具（浏览器）

```bash
dotnet workload install wasm-tools # 若未安装
dotnet run --project PreviewTool.Web
```

预览工具在浏览器中提供图形界面，可以实时预览动画效果。

## 🎮 Unity集成快速上手

### 步骤1：导入Unity集成包

1. 在Unity中创建一个新项目
2. 将`UnityIntegration`文件夹复制到项目的`Assets`文件夹
3. 创建一个C#脚本文件

### 步骤2：创建动画播放器

```csharp
using UnityEngine;
using UIAnimationRuntime.Unity;

public class MyUIAnimator : MonoBehaviour
{
    private UIAnimationBehaviour animator;

    void Start()
    {
        // 获取或添加动画组件
        animator = GetComponent<UIAnimationBehaviour>();
        if (animator == null)
        {
            animator = gameObject.AddComponent<UIAnimationBehaviour>();
        }

        // 设置动画
        animator.SetAnimation("MyAnimation");
        animator.autoPlay = true;  // 自动播放
    }

    void OnMouseDown()
    {
        // 点击时播放动画
        animator.Play();
    }
}
```

### 步骤3：在Unity中应用

1. 创建一个Cube或UI元素
2. 将`MyUIAnimator`脚本附加到该对象上
3. 播放场景并观察动画效果

## 🛠️ 常用操作

### 控制动画播放

```csharp
var player = AnimationEngineInstance.Instance.Play("AnimationName");

// 暂停
player.Pause();

// 恢复播放
player.Play();

// 停止
player.Stop();

// 设置循环
player.IsLooping = true;

// 设置播放速度
player.Speed = 2.0f;  // 2倍速度

// 跳转到指定时间
player.Seek(1.5);  // 跳转到1.5秒处
```

### 监听动画事件

```csharp
var player = new AnimationPlayer();
player.AnimationComplete += (sender, args) =>
{
    Console.WriteLine($"动画 {args.Animation.Name} 播放完成！");
};
```

### 获取动画当前状态

```csharp
var animation = AnimationEngineInstance.Instance.GetAnimation("MyAnimation");
var values = animation.GetValues(1.0);  // 获取1.0秒时的值

foreach (var group in values)
{
    foreach (var property in group.Value)
    {
        Console.WriteLine($"{property.Key}: {property.Value}");
    }
}
```

## 🎯 最佳实践

### 1. 为动画命名

```csharp
// 好
var animation = AnimationFactory.CreateMove(
    "PlayerMoveRight",  // 描述性的名称
    0, 0, 100, 0, 2.0
);

// 避免
var animation = AnimationFactory.CreateMove(
    "Animation1",  // 无意义的名称
    0, 0, 100, 0, 2.0
);
```

### 2. 使用合适的缓动

```csharp
// 移动动画 - 较自然
"EaseInOutQuad"

// 缩放动画 - 有点弹性
"EaseOutElastic"

// 淡入淡出 - 柔和
"EaseInOutSine"

// 弹跳效果
"EaseOutBounce"
```

### 3. 合理设置持续时间

```csharp
// 快速反馈
0.3  // 按钮点击反馈

// 标准过渡
1.0  // 常用过渡时间

// 复杂动画
2.0  // 复杂动画

// 特殊效果
3.0+ // 需要突出效果的动画
```

### 4. 重复使用动画

```csharp
// 注册一次，多次使用
AnimationEngineInstance.Instance.RegisterAnimation(animation);

// 在不同地方播放
AnimationEngineInstance.Instance.Play("SharedAnimation");
```

## 📚 更多资源

- [API文档](./Documentation/API_Documentation.md) - 完整的API参考
- [README](./README.md) - 项目概述和特性
- [Examples](./Examples/) - 更多示例代码

## ❓ 常见问题

### Q: 如何创建无限循环动画？
A: 设置`IsLooping = true`：
```csharp
player.IsLooping = true;
player.Play();  // 将无限播放
```

### Q: 如何同时播放多个动画？
A: 每个动画创建独立的播放器：
```csharp
var player1 = AnimationEngineInstance.Instance.Play("Animation1");
var player2 = AnimationEngineInstance.Instance.Play("Animation2");
```

### Q: 如何调整动画播放速度？
A: 设置`Speed`属性：
```csharp
player.Speed = 0.5f;  // 慢速播放
player.Speed = 2.0f;  // 快速播放
```

### Q: 如何在动画完成时执行代码？
A: 订阅事件：
```csharp
player.AnimationComplete += (sender, args) =>
{
    // 动画完成时执行
    Console.WriteLine("动画播放完毕！");
};
```

## 🎉 恭喜！

您已经学会了如何使用UI动画运行时框架。现在您可以：

1. ✅ 创建简单的移动、缩放、淡入淡出动画
2. ✅ 创建复合动画（多个属性同时变化）
3. ✅ 使用组件创建复杂的序列动画
4. ✅ 创建特殊效果（弹跳、脉冲、波形等）
5. ✅ 控制动画播放（播放、暂停、停止、跳转）
6. ✅ 在Unity中使用动画
7. ✅ 使用预览工具实时预览动画

接下来，您可以：
- 查看[API文档](./Documentation/API_Documentation.md)了解更多功能
- 运行[示例项目](./Examples/)学习更多技巧
- 在Unity中集成动画创建游戏UI效果
- 使用预览工具（`PreviewTool.Web`）快速测试动画

祝您使用愉快！🎨✨
