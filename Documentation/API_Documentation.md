# API文档

## 核心类

### Vector2

二维向量结构，用于表示位置、缩放等二维属性。

#### 构造函数
```csharp
public Vector2(float x, float y)
```

#### 属性
- `X`: float - X坐标
- `Y`: float - Y坐标
- `Zero`: Vector2 - 零向量 (0, 0)
- `One`: Vector2 - 单位向量 (1, 1)

#### 方法
```csharp
// 加法
Vector2 Add(Vector2 other)

// 乘法（标量）
Vector2 Multiply(float scalar)

// 计算距离
float Distance(Vector2 other)
```

### Color

颜色结构，包含RGBA四个通道。

#### 构造函数
```csharp
public Color(float r, float g, float b, float a = 1f)
```

#### 静态方法
```csharp
// 从RGB创建
Color FromRGB(float r, float g, float b, float a = 1f)

// 插值
Color Lerp(Color a, Color b, float t)

// 预定义颜色
Color Transparent
Color White
Color Black
```

## 轨道系统

### ITrack<T>

轨道接口，定义时间序列上的动画行为。

#### 方法
```csharp
// 添加关键帧
void AddKeyframe(double time, T value, EasingFunction? easing = null)

// 获取插值后的值
T GetValue(double time)

// 获取所有关键帧
IReadOnlyList<Keyframe<T>> GetKeyframes()
```

### FloatTrack

浮点数动画轨道，用于位置、透明度、旋转等连续值动画。

#### 构造函数
```csharp
public FloatTrack(string name, float defaultValue = 0f)
```

### VectorTrack

向量动画轨道，用于位置、缩放等二维向量动画。

#### 构造函数
```csharp
public VectorTrack(string name, Vector2 defaultValue = default)
```

### ColorTrack

颜色动画轨道，用于颜色变化动画。

#### 构造函数
```csharp
public ColorTrack(string name, Color defaultValue = default)
```

## 轨道组和动画序列

### TrackGroup

轨道组，组合多个轨道形成完整的动画。

#### 构造函数
```csharp
public TrackGroup(string name)
```

#### 方法
```csharp
// 添加轨道
void AddTrack(ITrack track)

// 移除轨道
bool RemoveTrack(ITrack track)

// 获取轨道
T? GetTrack<T>(string trackName)

// 获取所有轨道
IReadOnlyList<ITrack> GetAllTracks()

// 获取指定时间的值
Dictionary<string, object> GetValues(double time)
```

### AnimationSequence

动画序列，包含多个轨道组的完整动画定义。

#### 构造函数
```csharp
public AnimationSequence(string name)
```

#### 方法
```csharp
// 添加轨道组
void AddTrackGroup(TrackGroup group)

// 获取所有轨道组
IReadOnlyList<TrackGroup> GetTrackGroups()

// 获取指定时间的值
Dictionary<string, Dictionary<string, object>> GetValues(double time)
```

## 动画组件

### AnimationComponent

动画组件基类。

#### 抽象方法
```csharp
public abstract string Name { get; }
public abstract double Duration { get; }
public abstract TrackGroup CreateTrackGroup();
```

### PositionAnimation

位置动画组件。

#### 静态方法
```csharp
// 创建弹跳位置动画
public static PositionAnimation CreateBounce(
    Vector2 start, Vector2 end, double duration)

// 创建弹性位置动画
public static PositionAnimation CreateElastic(
    Vector2 start, Vector2 end, double duration)
```

### ScaleAnimation

缩放动画组件。

#### 静态方法
```csharp
// 创建脉冲缩放动画
public static ScaleAnimation CreatePulse(
    Vector2 startScale, Vector2 endScale,
    double duration, EasingFunction? easing = null)
```

### FadeAnimation

透明度动画组件。

#### 静态方法
```csharp
// 创建淡入动画
public static FadeAnimation CreateFadeIn(
    double duration, EasingFunction? easing = null)

// 创建淡出动画
public static FadeAnimation CreateFadeOut(
    double duration, EasingFunction? easing = null)
```

### ColorAnimation

颜色动画组件。

#### 静态方法
```csharp
// 创建闪烁动画
public static TrackGroup CreateBlink(
    Color color1, Color color2, double duration,
    int blinkCount, EasingFunction? easing = null)
```

### CompositeAnimation

复合动画组件，用于组合多个动画。

#### 静态方法
```csharp
// 序列组合
public static CompositeAnimation CreateSequence(
    string name, params AnimationComponent[] components)

// 并行组合
public static CompositeAnimation CreateParallel(
    string name, params AnimationComponent[] components)

// 循环组合
public static CompositeAnimation CreateLooping(
    string name, AnimationComponent component, int loopCount)

// 延迟组合
public static CompositeAnimation CreateDelayed(
    string name, AnimationComponent delayAnimation,
    AnimationComponent mainAnimation)

// 波形动画
public static TrackGroup CreateWaveAnimation(
    string name, float amplitude, double duration,
    float frequency = 1.0f, EasingType easingType = EasingType.EaseInOutSine)

// 弹跳球动画
public static TrackGroup CreateBounceBall(
    Vector2 startPosition, Vector2 endPosition,
    double duration, int bounceCount = 3, float bounceHeight = 50)

// 打字机效果
public static TrackGroup CreateTypewriter(
    string text, double duration, float defaultAlpha = 1.0f)
```

## 运行时引擎

### AnimationPlayer

动画播放器。

#### 属性
```csharp
public AnimationSequence? CurrentAnimation { get; }
public PlayState State { get; }
public double CurrentTime { get; }
public float Speed { get; set; }
public bool IsLooping { get; set; }
```

#### 方法
```csharp
// 加载动画
void Load(AnimationSequence animation)

// 播放
void Play()

// 暂停
void Pause()

// 停止
void Stop()

// 跳转
void Seek(double time)

// 注册值变化回调
void RegisterValueChangedHandler(
    Action<Dictionary<string, Dictionary<string, object>>> handler)
```

#### 事件
```csharp
// 动画完成
public event EventHandler<AnimationCompleteEventArgs>? AnimationComplete

// 关键帧到达
public event EventHandler<KeyframeEventArgs>? KeyframeReached
```

### AnimationEngine

全局动画管理器。

#### 方法
```csharp
// 注册动画
void RegisterAnimation(AnimationSequence animation)

// 播放动画
AnimationPlayer Play(string animationName)

// 创建播放器
AnimationPlayer CreatePlayer(string animationName)

// 停止指定动画
void Stop(string animationName)

// 停止所有动画
void StopAll()

// 暂停指定动画
void Pause(string animationName)

// 恢复指定动画
void Resume(string animationName)

// 获取活动播放器
IEnumerable<AnimationPlayer> GetActivePlayers(string? animationName = null)
```

### 静态属性
```csharp
// 单例实例
public static AnimationEngine Instance
```

## AI友好API

### AnimationFactory

动画工厂，提供静态方法创建常用动画。

#### 方法
```csharp
// 移动动画
public static AnimationSequence CreateMove(
    string name, float startX, float startY,
    float endX, float endY, double duration,
    string easingName = "EaseInOutQuad")

// 缩放动画
public static AnimationSequence CreateScale(
    string name, float startScaleX, float startScaleY,
    float endScaleX, float endScaleY, double duration,
    string easingName = "EaseInOutQuad")

// 淡入动画
public static AnimationSequence CreateFadeIn(
    string name, double duration,
    string easingName = "EaseInSine")

// 淡出动画
public static AnimationSequence CreateFadeOut(
    string name, double duration,
    string easingName = "EaseOutSine")

// 颜色变化动画
public static AnimationSequence CreateColorChange(
    string name, float startR, float startG, float startB,
    float endR, float endG, float endB, double duration,
    string easingName = "EaseInOutQuad")

// 复合动画
public static AnimationSequence CreateComposite(
    string name,
    Dictionary<string, object> startValues,
    Dictionary<string, object> endValues,
    double duration,
    string easingName = "EaseInOutQuad")

// 弹跳动画
public static AnimationSequence CreateBounce(
    string name, float startX, float startY,
    float bounceHeight, double duration,
    int bounceCount = 3)

// 序列动画
public static AnimationSequence CreateSequence(
    string name,
    params (double startTime, AnimationSequence animation)[] animations)

// 脉冲动画
public static AnimationSequence CreatePulse(
    string name, float startScale, float peakScale,
    double duration)

// 波形动画
public static AnimationSequence CreateWave(
    string name, string property, float amplitude,
    double duration, float frequency = 1.0f)
```

### AnimationBuilder

动画参数构建器，支持链式调用。

#### 方法
```csharp
// 添加位置动画
public AnimationBuilder AddPosition(
    float startX, float startY, float endX, float endY,
    double duration, string easing = "EaseInOutQuad")

// 添加缩放动画
public AnimationBuilder AddScale(
    float startX, float startY, float endX, float endY,
    double duration, string easing = "EaseInOutQuad")

// 添加透明度动画
public AnimationBuilder AddFade(
    float startAlpha, float endAlpha, double duration,
    string easing = "EaseInOutSine")

// 构建动画
public AnimationSequence Build()
```

#### 使用示例
```csharp
var animation = new AnimationBuilder("MyAnimation")
    .AddPosition(0, 0, 100, 100, 2.0)
    .AddScale(1, 1, 1.5, 1.5, 2.0)
    .AddFade(1, 0, 2.0)
    .Build();
```

## 缓动函数

### 内置缓动函数

```csharp
// 线性
double Linear(double t)

// 二次缓入
double EaseInQuad(double t)

// 二次缓出
double EaseOutQuad(double t)

// 二次缓入缓出
double EaseInOutQuad(double t)

// 三次缓入
double EaseInCubic(double t)

// 三次缓出
double EaseOutCubic(double t)

// 三次缓入缓出
double EaseInOutCubic(double t)

// 弹性缓出
double EaseOutElastic(double t)

// 弹性缓入
double EaseInElastic(double t)

// 弹跳缓出
double EaseOutBounce(double t)

// 弹跳缓入
double EaseInBounce(double t)

// 正弦缓入缓出
double EaseInOutSine(double t)
```

### 缓动函数组合

```csharp
// 反转缓动
EasingFunction Invert(EasingFunction easing)

// 组合多个缓动
EasingFunction Combine(params EasingFunction[] easings)

// 创建贝塞尔曲线缓动
EasingFunction CreateBezier(double x1, double y1, double x2, double y2)
```

## Unity集成

### UIAnimationBehaviour

Unity行为组件。

#### 属性
```csharp
[SerializeField] private string animationName = "";
[SerializeField] private bool autoPlay = false;
[SerializeField] private bool loop = false;
[SerializeField] private float speed = 1.0f;
```

#### 方法
```csharp
public void Play()
public void Pause()
public void Stop()
public void SetAnimation(string name)
```

### Unity适配器

#### Vector2适配
```csharp
// Runtime Vector2 to Unity Vector3
Vector3 ToVector3(Core.Vector2 vector2, float z = 0)

// Unity Vector3 to Runtime Vector2
Core.Vector2 ToRuntimeVector2(Vector3 vector3)

// Unity Vector2 to Runtime Vector2
Core.Vector2 ToRuntimeVector2(Vector2 vector2)
```

#### Color适配
```csharp
// Runtime Color to Unity Color
Color ToUnityColor(Core.Color runtimeColor)

// Unity Color to Runtime Color
Core.Color ToRuntimeColor(Color unityColor)
```

### 动画导入器

```csharp
// 从JSON导入动画
AnimationSequence ImportFromJson(string jsonPath)

// 导入并注册
bool ImportAndRegister(string jsonPath)

// 导出为JSON
bool ExportToJson(AnimationSequence animation, string outputPath)
```
