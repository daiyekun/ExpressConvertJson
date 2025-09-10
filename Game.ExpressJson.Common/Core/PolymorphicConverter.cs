using Game.ExpressJson.Common.Dto;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Game.ExpressJson.Common.Core
{
    /// <summary>
    /// 自定义json系列化器
    /// </summary>
    public sealed class PolymorphicConverter : JsonConverter<ExpressionDto>
    {
        public override ExpressionDto? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject)
                throw new JsonException("Expected StartObject token.");

            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;

            if (!root.TryGetProperty("$discriminator", out var disc))
                throw new JsonException("Missing $discriminator property.");

            string discriminator = disc.GetString()!;

            ExpressionDto? dto = discriminator switch
            {
                "lambda" => root.Deserialize<LambdaDto>(options),
                "block" => root.Deserialize<BlockDto>(options),
                "try" => root.Deserialize<TryDto>(options),
                "binary" => root.Deserialize<BinaryDto>(options),
                "unary" => root.Deserialize<UnaryDto>(options),
                "const" => root.Deserialize<ConstantDto>(options),
                "param" => root.Deserialize<ParameterDto>(options),
                "call" => root.Deserialize<CallDto>(options),
                "member" => root.Deserialize<MemberDto>(options),
                "cond" => root.Deserialize<ConditionalDto>(options),
                "loop" => root.Deserialize<LoopDto>(options),
                "goto" => root.Deserialize<GotoDto>(options),
                "label" => root.Deserialize<LabelDto>(options),
                "switch" => root.Deserialize<SwitchDto>(options),
                "index" => root.Deserialize<IndexDto>(options),
                "listInit" => root.Deserialize<ListInitDto>(options),
                "memberInit" => root.Deserialize<MemberInitDto>(options),
                "new" => root.Deserialize<NewDto>(options),
                "default" => root.Deserialize<DefaultDto>(options),
                "quote" => root.Deserialize<QuoteDto>(options),
                "invoke" => root.Deserialize<InvocationDto>(options),
                "runVars" => root.Deserialize<RuntimeVariablesDto>(options),
                _ => throw new NotSupportedException($"Unknown discriminator: {discriminator}")
            };

            return dto;
        }

        public override void Write(Utf8JsonWriter writer, ExpressionDto value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("$discriminator", value switch
            {
                LambdaDto => "lambda",
                BlockDto => "block",
                TryDto => "try",
                BinaryDto => "binary",
                UnaryDto => "unary",
                ConstantDto => "const",
                ParameterDto => "param",
                CallDto => "call",
                MemberDto => "member",
                ConditionalDto => "cond",
                LoopDto => "loop",
                GotoDto => "goto",
                LabelDto => "label",
                SwitchDto => "switch",
                IndexDto => "index",
                ListInitDto => "listInit",
                MemberInitDto => "memberInit",
                NewDto => "new",
                DefaultDto => "default",
                QuoteDto => "quote",
                InvocationDto => "invoke",
                RuntimeVariablesDto => "runVars",
                _ => throw new NotSupportedException($"Unknown DTO: {value.GetType().Name}")
            });
            foreach (var prop in value.GetType().GetProperties())
            {
                writer.WritePropertyName(prop.Name);
                JsonSerializer.Serialize(writer, prop.GetValue(value), prop.PropertyType, options);
            }
            writer.WriteEndObject();
        }
    }
}
