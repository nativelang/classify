# Windows ARM64 Testing Report

**Project:** NativeLang Classify

**Testing Date:** December 2026

**Testing Type:** Exploratory Testing

## 1. Overview

This document records exploratory testing of NativeLang Classify on a Windows ARM64 machine.

The purpose was to evaluate installation, platform compatibility, basic classification behaviour, and response times in standalone and service modes.

This was a small exploratory test rather than an exhaustive compatibility or performance benchmark.

## 2. Test Environment

| Component | Details |
|---|---|
| Operating System | Windows 11 |
| System Architecture | ARM64 |
| Processor | Qualcomm Snapdragon X Elite – X1E78100 |
| Node.js Version | v24.21.0 |
| Node.js Architecture | x64 (running under emulation) |
| npm Version | 11.19.0 |
| Package | `@nativelang/classify` |
| Package Version | 0.6.2 |
| Model | Compact (small language model used by default) |

## 3. Installation and Compatibility Testing

The package was installed using npm.

### Observations

- Installation completed successfully.
- npm audit reported zero vulnerabilities at the time of installation.
- The package detected the ARM64 platform and downloaded the ARM64 native build.
- This occurred even though Node.js reported its architecture as x64.
- Classification requests executed successfully on the test machine.

This was an interesting compatibility observation because Node.js was running under x64 emulation while the package selected the ARM64 native build.

## 4. Functional Testing

The package was tested using three categories:

- Positive
- Negative
- Neutral

The following examples were used to evaluate basic sentiment classification.

| # | Test Input | Expected Result | Actual Result | Status |
|---|---|---|---|---|
| 1 | This is a terrible movie. | Negative | Negative | Matched |
| 2 | This movie was absolutely wonderful! | Positive | Positive | Matched |
| 3 | The movie was released on Friday. | Neutral | `null` | No match |
| 4 | The movie was okay, neither good nor bad. | Neutral | Neutral | Matched |
| 5 | The movie is two hours long. | Neutral | `null` | No match |
| 6 | I didn't hate it. | Positive | `null` | No match |

### Observations

- Clear positive and negative statements returned the expected categories.
- An explicitly neutral opinion was also classified correctly.
- Two factual statements returned `null`.
- An indirect expression also returned `null`.
- Some of these cases independently reproduced behaviour previously reported by another tester.

The expected results represent the classifications anticipated during testing. A `null` response is recorded as a no-match result rather than a confirmed defect, since the model may intentionally return no match when it cannot confidently assign a category.

## 5. Performance Testing

### 5.1 Standalone Mode

Classification requests were executed directly using Node.js.

Observed response times from the test runs included:

| Measurement | Response Time |
|---|---:|
| First recorded call | 10.988 seconds |
| Second recorded call | 9.637 seconds |
| Subsequent calls | Approximately 0.259–0.331 seconds |

Response times varied between the initial and subsequent requests.

### 5.2 Service Mode

Service mode was tested using the following environment variable:

```bash
export NATIVELANG_CLASSIFY_SERVICE=1
node index.js
```

The service was started and classification requests were executed while it remained running.

### Observations

- The service remained ready across subsequent requests.
- The same service instance handled the additional requests.
- The model load time remained unchanged in the service status output.
- No service errors were reported during the recorded test session.

### 5.3 100-Character Input Test

A separate benchmark script was created to test the same 100-character input three times.

**Test input:**

> I contacted customer support yesterday. They resolved my issue quickly, and I am very happy with it.

| Run | Input Length | Classification Result | Response Time |
|---|---:|---|---:|
| 1 | 100 characters | Positive | 6.181 seconds |
| 2 | 100 characters | Positive | 2.396 seconds |
| 3 | 100 characters | Positive | 0.572 seconds |

All three requests returned the positive category.

Response times varied across the three requests, even though the service was already running.

These measurements represent observed request-response times on this particular machine. They should not be treated as a controlled benchmark or a direct comparison with other hardware.

## 6. Potential Use Case

One possible application of the package is customer feedback categorization.

For example, incoming customer feedback could be classified into:

- Positive
- Negative
- Neutral

This could help organize feedback and identify general customer sentiment.

## 7. Overall Assessment

| Area | Observation |
|---|---|
| Installation | Completed successfully |
| Platform detection | ARM64 build downloaded successfully |
| Ease of understanding | Project purpose was straightforward to understand |
| Basic classification | Clear positive and negative examples worked as expected |
| No-match behaviour | Some factual and indirect inputs returned `null` |
| Standalone performance | Initial and subsequent response times varied |
| Service mode | Service remained ready during the recorded tests |
| Windows ARM64 execution | Package executed successfully |

## 8. Testing Scope and Limitations

- Testing was performed on one Windows ARM64 machine.
- Functional testing used a small set of sentiment examples.
- Performance measurements were exploratory and not controlled benchmarks.
- Results may vary depending on hardware, environment, and execution conditions.
- No changes were made to the package itself during testing.

## 9. Conclusion

NativeLang Classify installed and executed successfully on the tested Windows 11 ARM64 environment.

The testing provided observations about native platform detection, basic classification behaviour, and response-time variation in standalone and service modes.
