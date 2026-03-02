```mermaid
flowchart TD
    A[Document Verification Request] --> B{Validate Request}
    B -->|Invalid| C[Return Error: Invalid Request]
    B -->|Valid| D[Step 1: OCR Analysis<br/>Extract Text from Document]
    
    D --> E{OCR Successful?}
    E -->|No| F[Return Error: Request Better Image]
    E -->|Yes| G{Document Type<br/>Requires Photo?}
    
    G -->|Yes| H{User Image<br/>Provided?}
    H -->|No| I[Return Error: Missing User Image]
    H -->|Yes| J[Step 2: Facial Comparison]
    
    J --> K[Find Person in Document<br/>using AI Agent]
    K --> L[Crop Face from Document]
    L --> M[Compare Faces<br/>using Face Compare Service]
    M --> N{Face Match<br/>Above Threshold?}
    N -->|No| O[Return Error: Face Mismatch]
    
    G -->|No| P[Step 3: AI Orchestration]
    N -->|Yes| P
    
    P --> Q[Completeness & Correctness Agent<br/>Analyze Document Quality]
    Q --> R[Workflow Instruction Agent<br/>Make Decision]
    R --> S{Can Proceed?}
    
    S -->|No| T[Return Verification Failed<br/>with User Message]
    S -->|Yes| U[Step 4: Data Extraction<br/>Extract Structured Data]
    
    U --> V{Extraction<br/>Successful?}
    V -->|No| W[Return Error: Data Extraction Failed]
    V -->|Yes| X[Step 5: Document Validation<br/>Validate Extracted Data]
    
    X --> Y{Validation<br/>Passed?}
    Y -->|No| Z[Handle Validation Failure<br/>using AI Decision]
    Z --> AA[Return Verification Failed]
    Y -->|Yes| BB[Step 6: Final Verification]
    
    BB --> CC{Overall Status<br/>Pass All Checks?}
    CC -->|Yes| DD[Return Success:<br/>Document Verified]
    CC -->|No| EE[Return Failed:<br/>Verification Incomplete]
    
    style A fill:#e1f5fe
    style DD fill:#c8e6c9
    style C fill:#ffcdd2
    style F fill:#ffcdd2
    style I fill:#ffcdd2
    style O fill:#ffcdd2
    style T fill:#ffcdd2
    style W fill:#ffcdd2
    style AA fill:#ffcdd2
    style EE fill:#ffcdd2
```