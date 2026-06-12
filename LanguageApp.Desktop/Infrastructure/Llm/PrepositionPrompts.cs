using System.Text;

namespace LanguageApp.Desktop.Infrastructure.Llm;

public static class PrepositionPrompts
{
    public const string GenerationSystem =
        "You are a language teaching assistant that creates exercises for small function words " +
        "(prepositions like on/in/at, and similar word types). " +
        "Always respond with valid JSON only, matching the requested schema.";

    public const string EvaluationSystem =
        "You are a language teaching assistant that evaluates student answers for grammar-word exercises. " +
        "Always respond with valid JSON only, matching the requested schema.";

    public static string BuildGenerationUserMessage(
        string practiceTerm,
        string termType,
        string definition,
        string nativeLanguage,
        string targetLanguage)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Create a writing exercise for the {termType} \"{practiceTerm}\".");
        sb.AppendLine();
        sb.AppendLine($"Definition: {definition}");
        sb.AppendLine($"Native language of the learner: {nativeLanguage}");
        sb.AppendLine($"Target language for their answer: {targetLanguage}");
        sb.AppendLine("Pick a clear, concrete everyday context.");
        sb.AppendLine();
        sb.AppendLine("Return JSON with exactly these keys:");
        sb.AppendLine("{");
        sb.AppendLine($"  \"practiceTermText\": \"{practiceTerm}\",");
        sb.AppendLine($"  \"termType\": \"{termType}\",");
        sb.AppendLine($"  \"targetLanguageCode\": \"{targetLanguage}\",");
        sb.AppendLine($"  \"scenarioNative\": \"<1-2 sentences in {nativeLanguage} describing an everyday situation>\",");
        sb.AppendLine($"  \"sentenceNative\": \"<One sentence in {nativeLanguage} that the learner should translate; it should naturally invite using '{practiceTerm}' in {targetLanguage}>\",");
        sb.AppendLine($"  \"sentenceTarget\": \"<The same idea translated to {targetLanguage}, using '{practiceTerm}' correctly>\"");
        sb.AppendLine("}");
        return sb.ToString();
    }

    public static string BuildEvaluationUserMessage(
        string practiceTerm,
        string termType,
        string targetLanguage,
        string sentenceTarget,
        string userAnswer)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"The student is practicing the {termType} \"{practiceTerm}\" in {targetLanguage}.");
        sb.AppendLine();
        sb.AppendLine($"Reference sentence (model answer): {sentenceTarget}");
        sb.AppendLine($"Student's answer: {userAnswer}");
        sb.AppendLine();
        sb.AppendLine($"Evaluate whether the student correctly used \"{practiceTerm}\" (as a {termType}) in their sentence.");
        sb.AppendLine("The wording does not need to match the reference exactly, but the word choice must be correct and the meaning appropriate.");
        sb.AppendLine();
        sb.AppendLine("Return JSON with exactly these keys:");
        sb.AppendLine("{");
        sb.AppendLine("  \"isCorrect\": <true or false>,");
        sb.AppendLine($"  \"feedback\": \"<Short constructive feedback in {targetLanguage}>\",");
        sb.AppendLine("  \"correctExample\": \"<Optional improved sentence if incorrect; null if correct>\"");
        sb.AppendLine("}");
        return sb.ToString();
    }
}
