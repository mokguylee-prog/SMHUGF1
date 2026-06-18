"""
all-MiniLM-L6-v2 모델 사용 예제
"""
from sentence_transformers import SentenceTransformer
import numpy as np

# 로컬 모델 로드
model = SentenceTransformer('./models/all-MiniLM-L6-v2')

# 예제 1: 문장을 벡터로 변환
print("=" * 50)
print("예제 1: 문장을 벡터로 변환")
print("=" * 50)

sentences = [
    "This is an example sentence",
    "Each sentence is converted to a vector"
]

embeddings = model.encode(sentences)
print(f"문장 개수: {len(sentences)}")
print(f"벡터 차원: {embeddings[0].shape}")
print(f"첫 번째 벡터 샘플 (처음 10개): {embeddings[0][:10]}")

# 예제 2: 문장 간 유사도 계산
print("\n" + "=" * 50)
print("예제 2: 문장 간 유사도 계산")
print("=" * 50)

from sklearn.metrics.pairwise import cosine_similarity

query = "This is a test sentence"
sentences = [
    "This is a test sentence",
    "This is another test",
    "Completely different topic"
]

query_embedding = model.encode(query)
sentences_embeddings = model.encode(sentences)

similarities = cosine_similarity([query_embedding], sentences_embeddings)[0]

for i, (sentence, similarity) in enumerate(zip(sentences, similarities)):
    print(f"{i+1}. '{sentence}'")
    print(f"   유사도: {similarity:.4f}\n")

# 예제 3: 한국어 처리 (주의: 성능 낮음)
print("=" * 50)
print("예제 3: 한국어 처리 (참고: 영어보다 성능 낮음)")
print("=" * 50)

ko_sentences = [
    "이것은 테스트 문장입니다",
    "완전히 다른 주제입니다"
]

ko_embeddings = model.encode(ko_sentences)
ko_similarity = cosine_similarity([ko_embeddings[0]], [ko_embeddings[1]])[0][0]

print(f"문장 1: '{ko_sentences[0]}'")
print(f"문장 2: '{ko_sentences[1]}'")
print(f"유사도: {ko_similarity:.4f}")
print("\n참고: 한국어 처리를 위해서는 KoSimCSE나 multilingual 모델을 권장합니다.")
