using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConsoleApp_ExpressJSon.System.text.Jsontool
{
    public class ExpressionDtoJsonConverter : JsonConverter<ExpressionDto>
    {
        public override ExpressionDto Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException();
            }

            var expressionDto = new ExpressionDto();
            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    break;
                }

                if (reader.TokenType == JsonTokenType.PropertyName)
                {
                    string propertyName = reader.GetString();
                    reader.Read();

                    switch (propertyName)
                    {
                        case "NodeType":
                            expressionDto.NodeType = JsonSerializer.Deserialize<NodeType>(ref reader, options);
                            break;
                        case "TypeName":
                            expressionDto.TypeName = reader.GetString();
                            break;
                        case "Value":
                            expressionDto.Value = JsonSerializer.Deserialize<object>(ref reader, options);
                            break;
                        case "Name":
                            expressionDto.Name = reader.GetString();
                            break;
                        case "Arguments":
                            expressionDto.Arguments = JsonSerializer.Deserialize<List<ExpressionDto>>(ref reader, options);
                            break;
                        case "Operand":
                            expressionDto.Operand = JsonSerializer.Deserialize<ExpressionDto>(ref reader, options);
                            break;
                        case "Left":
                            expressionDto.Left = JsonSerializer.Deserialize<ExpressionDto>(ref reader, options);
                            break;
                        case "Right":
                            expressionDto.Right = JsonSerializer.Deserialize<ExpressionDto>(ref reader, options);
                            break;
                        case "Test":
                            expressionDto.Test = JsonSerializer.Deserialize<ExpressionDto>(ref reader, options);
                            break;
                        case "IfTrue":
                            expressionDto.IfTrue = JsonSerializer.Deserialize<ExpressionDto>(ref reader, options);
                            break;
                        case "IfFalse":
                            expressionDto.IfFalse = JsonSerializer.Deserialize<ExpressionDto>(ref reader, options);
                            break;
                        case "MemberName":
                            expressionDto.MemberName = reader.GetString();
                            break;
                        case "Object":
                            expressionDto.Object = JsonSerializer.Deserialize<ExpressionDto>(ref reader, options);
                            break;
                        case "Parameters":
                            expressionDto.Parameters = JsonSerializer.Deserialize<List<ParameterDto>>(ref reader, options);
                            break;
                        case "Body":
                            expressionDto.Body = JsonSerializer.Deserialize<ExpressionDto>(ref reader, options);
                            break;
                        case "Expressions":
                            expressionDto.Expressions = JsonSerializer.Deserialize<List<ExpressionDto>>(ref reader, options);
                            break;
                        default:
                            throw new JsonException($"未知的属性 {propertyName}");
                    }
                }
            }

            return expressionDto;
        }

        public override void Write(Utf8JsonWriter writer, ExpressionDto value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();

            writer.WritePropertyName("NodeType");
            JsonSerializer.Serialize(writer, value.NodeType, options);

            writer.WritePropertyName("TypeName");
            JsonSerializer.Serialize(writer, value.TypeName, options);

            if (value.Value != null)
            {
                writer.WritePropertyName("Value");
                JsonSerializer.Serialize(writer, value.Value, options);
            }

            if (value.Name != null)
            {
                writer.WritePropertyName("Name");
                JsonSerializer.Serialize(writer, value.Name, options);
            }

            if (value.Arguments != null)
            {
                writer.WritePropertyName("Arguments");
                JsonSerializer.Serialize(writer, value.Arguments, options);
            }

            if (value.Operand != null)
            {
                writer.WritePropertyName("Operand");
                JsonSerializer.Serialize(writer, value.Operand, options);
            }

            if (value.Left != null)
            {
                writer.WritePropertyName("Left");
                JsonSerializer.Serialize(writer, value.Left, options);
            }

            if (value.Right != null)
            {
                writer.WritePropertyName("Right");
                JsonSerializer.Serialize(writer, value.Right, options);
            }

            if (value.Test != null)
            {
                writer.WritePropertyName("Test");
                JsonSerializer.Serialize(writer, value.Test, options);
            }

            if (value.IfTrue != null)
            {
                writer.WritePropertyName("IfTrue");
                JsonSerializer.Serialize(writer, value.IfTrue, options);
            }

            if (value.IfFalse != null)
            {
                writer.WritePropertyName("IfFalse");
                JsonSerializer.Serialize(writer, value.IfFalse, options);
            }

            if (value.MemberName != null)
            {
                writer.WritePropertyName("MemberName");
                JsonSerializer.Serialize(writer, value.MemberName, options);
            }

            if (value.Object != null)
            {
                writer.WritePropertyName("Object");
                JsonSerializer.Serialize(writer, value.Object, options);
            }

            if (value.Parameters != null)
            {
                writer.WritePropertyName("Parameters");
                JsonSerializer.Serialize(writer, value.Parameters, options);
            }

            if (value.Body != null)
            {
                writer.WritePropertyName("Body");
                JsonSerializer.Serialize(writer, value.Body, options);
            }

            if (value.Expressions != null)
            {
                writer.WritePropertyName("Expressions");
                JsonSerializer.Serialize(writer, value.Expressions, options);
            }

            writer.WriteEndObject();
        }
    }
}
