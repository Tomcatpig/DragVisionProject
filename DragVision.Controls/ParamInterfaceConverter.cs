using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DragVision.Controls
{
    /// <summary>
    /// ParamInterface的自定义JsonConverter，用于处理多态序列化
    /// </summary>
    public class ParamInterfaceConverter : JsonConverter<ParamInterface>
    {
        /// <summary>
        /// 读取JSON并反序列化为ParamInterface对象
        /// </summary>
        /// <param name="reader">JSON读取器</param>
        /// <param name="typeToConvert">要转换的类型</param>
        /// <param name="options">序列化选项</param>
        /// <returns>反序列化的ParamInterface对象</returns>
        public override ParamInterface Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // 由于ParamInterface是接口，无法直接反序列化，需要根据$type属性来确定具体类型并反序列化
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException();
            }

            using JsonDocument doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;
            
            // 获取$type属性
            if (!root.TryGetProperty("$type", out JsonElement typeElement))
            {
                throw new JsonException("Missing $type property");
            }
            
            string typeString = typeElement.GetString();
            Type type = Type.GetType(typeString);
            
            if (type == null)
            {
                throw new JsonException($"Unable to find type '{typeString}'");
            }
            
            // 反序列化对象
            var jsonObject = root.GetRawText();
            return (ParamInterface)JsonSerializer.Deserialize(jsonObject, type, options);
        }

        /// <summary>
        /// 将ParamInterface对象序列化为JSON
        /// </summary>
        /// <param name="writer">JSON写入器</param>
        /// <param name="value">要序列化的ParamInterface对象</param>
        /// <param name="options">序列化选项</param>
        public override void Write(Utf8JsonWriter writer, ParamInterface value, JsonSerializerOptions options)
        {
            // 创建一个包含$type属性的Json对象来支持多态反序列化
            writer.WriteStartObject();
            writer.WriteString("$type", value.GetType().AssemblyQualifiedName);
            
            // 序列化对象的属性
            foreach (var prop in value.GetType().GetProperties())
            {
                writer.WritePropertyName(prop.Name);
                JsonSerializer.Serialize(writer, prop.GetValue(value), prop.PropertyType, options);
            }
            
            writer.WriteEndObject();
        }
    }
}