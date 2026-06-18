"""
all-MiniLM-L6-v2 모델 다운로드 및 저장 스크립트
"""
import os
from sentence_transformers import SentenceTransformer

# 모델 저장 경로
model_save_path = "./models/all-MiniLM-L6-v2"

# 경로 생성
os.makedirs(model_save_path, exist_ok=True)

print("모델 다운로드 중...")
# 모델 다운로드
model = SentenceTransformer('sentence-transformers/all-MiniLM-L6-v2')

# 로컬에 저장
model.save(model_save_path)
print(f"[OK] 모델 저장 완료: {model_save_path}")

# 모델 정보 출력
print(f"\n모델 정보:")
print(f"  - 모델명: all-MiniLM-L6-v2")
print(f"  - 차원: 384")
print(f"  - 파일 크기: ~33MB")
print(f"  - 저장 경로: {os.path.abspath(model_save_path)}")
