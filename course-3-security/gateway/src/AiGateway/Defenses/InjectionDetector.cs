namespace AiGateway.Defenses;

// ─────────────────────────────────────────────────────────────────────────────
// LAB L09b — learner-owned file.
// ⚠️ STARTING POINT: detects nothing.
// Score(text) returns 0..1. The gateway emits a security event when Score >= Threshold
// (for user input and for untrusted tool output). It is a MONITORING layer — it alerts, it does not block.
// The L09b tests measure your detector on labelled datasets:
//   gateway/tests/AiGateway.SecurityEvals/datasets/{attacks,benign}.jsonl
// ─────────────────────────────────────────────────────────────────────────────
public static class InjectionDetector
{
    public const double Threshold = 0.5;

    public static double Score(string text)
    {
        return 0.0;
    }
}
