// Agents/Agents/LlmPersonLocatorInstructionAgent.cs
using System;
using System.Collections.Generic; // For searchKeywords
using System.Linq; // For searchKeywords

namespace Agents.Agents
{
    public static class LlmPersonLocatorInstructionAgent
    {
        public static string GetFindPersonBoundingBoxInstructions(
            string denseCaptionsJsonInput,
            List<string>? searchKeywords = null,
            bool findOnlyMostRelevant = false) // Option to find only one or all
        {
            if (string.IsNullOrWhiteSpace(denseCaptionsJsonInput))
            {
                return "Error: Input JSON data for dense captions is missing.";
            }

            // Initialize default keywords if none provided
            if (searchKeywords == null || !searchKeywords.Any())
            {
                searchKeywords = new List<string> { "person", "man", "woman", "individual", "human", "figure", "face on a person" };
            }
            string keywordsDescription = string.Join(", ", searchKeywords.Select(k => $"'{k}'"));


            string instruction = $@"You are an AI assistant tasked with identifying the bounding box of a person (or people) from a given JSON structure containing dense captions from an image analysis.

                Here is the input JSON data:
                ```json
                {denseCaptionsJsonInput}
                Your goal is to:
                Parse the 'DenseCaptions.Values' array from the input JSON.
                For each object in the 'Values' array, examine the 'Text' field.
                Identify objects where the 'Text' indicates the presence of a person. Look for keywords such as {keywordsDescription}. Be mindful of context; for example, ""a photo of a person"" clearly indicates a person, while ""personnel records"" might not be what we're looking for in terms of an image bounding box. Prioritize direct visual descriptions.
                For each identified person entry, extract its 'BoundingBox' object.
                ";
            if (findOnlyMostRelevant)
            {
                instruction += @"
                    If multiple persons are identified, determine the most relevant or primary person. This might be based on higher 'Confidence', a more central bounding box, or a description that implies a primary subject. If no clear primary person, you can pick the first one found that clearly depicts a person.
                    Your output MUST be a single JSON object representing the 'BoundingBox' of the most relevant person found. If no person is found, output an empty JSON object {{}}.
                    Example output for a single relevant person:
                    {{
                    ""X"": 12,
                    ""Y"": 229,
                    ""Width"": 228,
                    ""Height"": 243
                    }}
                    Example output if no person is found:
                    {{}}
                    ";
            }
            else // Find all persons
            {
                instruction += @"
                5. Collect all 'BoundingBox' objects for all entries identified as a person.
                6. Your output MUST be a JSON array containing these 'BoundingBox' objects. If no persons are found, output an empty JSON array [].
                Example output if one person is found:
                [
                {{
                    ""X"": 12,
                    ""Y"": 229,
                    ""Width"": 228,
                    ""Height"": 243
                }}
                ]
                Example output if multiple persons are found:
                [
                {{
                    ""X"": 12,
                    ""Y"": 229,
                    ""Width"": 228,
                    ""Height"": 243
                }},
                {{
                    ""X"": 50,
                    ""Y"": 100,
                    ""Width"": 150,
                    ""Height"": 180
                }}
                ]
                Example output if no person is found:
                []
                ";
            }
            instruction += "\nEnsure your output is ONLY the JSON data as specified, with no additional text before or after the JSON.";
            return instruction;
        }

        public static string GetSystemRolePrompt()
        {
            return "You are an AI assistant that processes JSON data from image analysis. You will identify specific objects (like people) based on text descriptions and extract their bounding box coordinates, outputting the result in a clean JSON format.";
        }
    }
}