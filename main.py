"""
all-MiniLM-L6-v2 모델 REST API 서버
"""
from fastapi import FastAPI
from pydantic import BaseModel
from sentence_transformers import SentenceTransformer
import numpy as np

# FastAPI 앱 생성
app = FastAPI(
    title="Sentence Embedding API",
    description="all-MiniLM-L6-v2 모델을 사용한 문장 임베딩 API",
    version="1.0.0"
)

# 모델 로드 (서버 시작 시 한 번만 로드)
model = SentenceTransformer('./models/all-MiniLM-L6-v2')

# 요청 데이터 형식 정의
class TextRequest(BaseModel):
    text: str

# 응답 데이터 형식 정의
class EmbeddingResponse(BaseModel):
    text: str
    embedding: list
    dimension: int

class HealthResponse(BaseModel):
    status: str
    model: str

# ==================== API 엔드포인트 ====================

@app.get("/health", response_model=HealthResponse)
def health_check():
    """서버 상태 확인"""
    return {
        "status": "ok",
        "model": "all-MiniLM-L6-v2"
    }

@app.post("/embed", response_model=EmbeddingResponse)
def embed_text(request: TextRequest):
    """
    문장을 384차원 벡터로 변환

    예제:
    ```
    {
        "text": "This is a sample sentence"
    }
    ```
    """
    embedding = model.encode(request.text)
    return {
        "text": request.text,
        "embedding": embedding.tolist(),
        "dimension": len(embedding)
    }

@app.post("/embed-batch")
def embed_batch(request: dict):
    """
    여러 문장을 일괄 임베딩

    요청 형식:
    ```
    {
        "texts": ["문장1", "문장2", "문장3"]
    }
    ```
    """
    texts = request.get("texts", [])
    if not texts:
        return {"error": "texts 필드는 필수입니다"}

    embeddings = model.encode(texts)
    return {
        "count": len(texts),
        "texts": texts,
        "embeddings": [emb.tolist() for emb in embeddings],
        "dimension": embeddings[0].shape[0]
    }

@app.post("/similarity")
def calculate_similarity(request: dict):
    """
    두 문장 간의 유사도 계산 (0~1)

    요청 형식:
    ```
    {
        "text1": "첫 번째 문장",
        "text2": "두 번째 문장"
    }
    ```
    """
    text1 = request.get("text1")
    text2 = request.get("text2")

    if not text1 or not text2:
        return {"error": "text1과 text2는 필수입니다"}

    from sklearn.metrics.pairwise import cosine_similarity

    embedding1 = model.encode(text1)
    embedding2 = model.encode(text2)

    similarity = cosine_similarity([embedding1], [embedding2])[0][0]

    return {
        "text1": text1,
        "text2": text2,
        "similarity": float(similarity)
    }

# ==================== 기본 경로 ====================

@app.get("/")
def root():
    """API 기본 정보"""
    return {
        "name": "Sentence Embedding API",
        "version": "1.0.0",
        "model": "all-MiniLM-L6-v2",
        "endpoints": {
            "GET /health": "서버 상태 확인",
            "POST /embed": "단일 문장 임베딩",
            "POST /embed-batch": "여러 문장 일괄 임베딩",
            "POST /similarity": "두 문장 유사도 계산",
            "GET /docs": "API 문서 (Swagger UI)"
        }
    }

if __name__ == "__main__":
    import uvicorn
    uvicorn.run(app, host="0.0.0.0", port=8000)
