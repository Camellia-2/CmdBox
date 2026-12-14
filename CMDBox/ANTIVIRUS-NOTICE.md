# 关于杀毒软件误报

## 一句话

`CMDBox.exe` 不是病毒。它是用 Windows 自带编译器编译的 C# 程序，不联网、不写注册表、不执行命令库里的任何命令，只做文本展示和复制。

## 为什么会被报

杀毒引擎判定"恶意"靠的是特征和信誉，不是真的跑了你的程序。这个程序有三个容易被扣分的点：

1. **命令库里包含安全测试方向的示例**（端口扫描、抓包、口令测试等）。这些是纯文本，程序从不执行，但引擎扫描字符串时会命中 `HackTool` 或 `Trojan` 的规则。
2. **没有代码签名**。签名需要付费证书，个人项目通常没有。没签名的陌生 exe 天然低信誉。
3. **体积小、单文件、双击即运行**——这恰好也是很多恶意程序的形态。

这类命中属于引擎策略，改几个字规避不掉，也解释不出来。

## 三步自查

拿到 exe 后可以这样确认它没问题：

1. **核对哈希**：Release 页面写了 SHA256，本地执行 `certutil -hashfile CMDBox.exe SHA256` 比对
2. **看数字签名**：右键 → 属性 → 数字签名，无签名是正常的（开源个人项目）
3. **自己编译**：源码在仓库 `src/` 里，用 README 里那条 `csc.exe` 命令编译一份，行为与发布版一致

## 三条真正有效的处理办法

### 1. 代码签名

签名后 Windows 会显示发布者名称，SmartScreen 不再拦截，多数引擎的启发式评分会降一档。

- 开源项目可申请 [SignPath Foundation](https://signpath.org/) 的免费签名，不必买证书
- 商业用途可购买 OV 证书（千元级/年），EV 证书可立刻获得 SmartScreen 信誉
- 本地自签证书只对自己机器有效，对别人无效

### 2. 向厂商提交误报

一旦某个引擎把文件加入白名单，全球用户都不再被报，这是唯一"一次性解决"的路径。

| 厂商 | 入口 |
| --- | --- |
| 微软 Defender | <https://www.microsoft.com/en-us/wdsi/filesubmission> → 选 "Software developer" → 上传 exe → 勾选"我认为这是误报" |
| 360 | <https://open.soft.360.cn/report.php> |
| 火绒 | 官方论坛「误报反馈」版块上传样本 |
| 腾讯电脑管家 | <https://guanjia.qq.com/online_server/report_url.html> |

提交说明可以直接用这段英文，比空着通过率高：

> This is a read-only offline command reference tool. It contains a plain-text database of Linux and Windows command usages for learning and daily administration. The executable performs no network access, installs nothing, and does not execute any of the documented commands. Strings such as "msfvenom" or "reverse_tcp" are documentation text, not functional code. Please whitelist.

微软一般 24–72 小时回结果，通过后需等下一次病毒库更新才生效。

### 3. 分发方式

- 优先发 zip 包，裸 exe 触发附件扫描的概率更高
- Release 里贴 SHA256，让人能自己校验
- 文件名别带 `hack`、`crack`、`tool` 之类的关键词，文件名本身也参与打分

## 使用建议

- 只从本仓库 Releases 下载，别用来路不明的转载版本
- 公司电脑有管控软件时，把程序目录加入信任列表
- 程序不联网，所以不存在"联网校验"导致的额外风险
