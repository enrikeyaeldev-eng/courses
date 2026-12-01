# Extension E3 — Cloud providers (free tier and paid)

**English** · [Español](README.es.md)

**English** · [Español](README.es.md)

**Time:** ~2 h · **Prerequisite:** Module 02

Everything in the core path runs locally for free. This extension connects the gateway to cloud models through the same `ChatClientFactory`, so you see that only configuration changes.

## Option A — Gemini free tier (no cost, needs a Google account)

Google's Gemini API has a free tier and an **OpenAI-compatible endpoint**. Free-tier limits change often and were cut in December 2025 per third-party reports. Check the current numbers in Google AI Studio.

1. Create an API key in Google AI Studio.
2. Configure a provider. The key goes in an environment variable, never in a file:

```bash
export Gateway__Providers__gemini__Type=openai
export Gateway__Providers__gemini__Endpoint=https://generativelanguage.googleapis.com/v1beta/openai/
export Gateway__Providers__gemini__Model=gemini-2.5-flash   # check current model names in AI Studio
export Gateway__Providers__gemini__ApiKey=<your key>
export Gateway__Routes__cloud__0=gemini
export Gateway__Routes__cloud__1=local                      # fall back to Ollama if the free quota runs out (429)
dotnet run --project capstone/src/AiGateway
```

3. Call with `"model":"cloud"`. Then exhaust the quota or use a wrong key and watch the fallback (429 is transient; 401 is not: which one falls back?).
4. Run the evals against it (`CHAT_MODEL` env var + the provider), and compare pass rate and latency with the local model.

> Free-tier data may be used by the provider to improve its models. Never send real customer data on a free tier.

## Option B — AWS Bedrock (**costs money**)

**Estimated cost for this whole extension: about US$0.05–0.50**, if you use a small model (e.g. Amazon Nova Micro or Claude Haiku-class) and run the eval suite once or twice. Bedrock bills per token. There is no idle cost for on-demand inference, so nothing needs tearing down. **Set an AWS Budget alert (e.g. US$5) before starting.**

1. In the AWS console, enable access to one small model in Amazon Bedrock (us-east-1).
2. Configure credentials the normal AWS way (`aws configure` or SSO; never in appsettings).
3. Configure:

```bash
export Gateway__Providers__bedrock__Type=bedrock
export Gateway__Providers__bedrock__Region=us-east-1
export Gateway__Providers__bedrock__Model=amazon.nova-micro-v1:0   # use a model id you enabled
export Gateway__Routes__aws__0=bedrock
export Gateway__Routes__aws__1=local
export Gateway__Prices__2__Model=amazon.nova-micro-v1:0
export Gateway__Prices__2__InputPerMillion=0.035    # check current Bedrock pricing for your model and region
export Gateway__Prices__2__OutputPerMillion=0.14
```

4. Chat with `"model":"aws"` and check `GET /v1/usage`: now `costUsd` is non-zero.
5. Cleanup: remove the environment variables. Optionally revoke model access. No resources are left running.

Course 2 deploys the gateway to AWS and uses Bedrock with IAM roles instead of keys.
