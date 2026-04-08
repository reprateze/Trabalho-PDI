import cv2
import numpy as np
import os
import sys

if len(sys.argv) < 2:
    print("Uso: python detector_folha.py caminho_da_imagem")
    sys.exit(1)

caminho_imagem = sys.argv[1]

imagem = cv2.imread(caminho_imagem)

if imagem is None:
    print("Erro ao carregar a imagem.")
    sys.exit(1)

os.makedirs("resultados", exist_ok=True)

# 1. Original
cv2.imwrite("resultados/1_original.jpg", imagem)

# 2. Gaussiano
gaussiano = cv2.GaussianBlur(imagem, (5, 5), 0)
cv2.imwrite("resultados/2_gaussiano.jpg", gaussiano)

# 3. Cinza
cinza = cv2.cvtColor(gaussiano, cv2.COLOR_BGR2GRAY)
cv2.imwrite("resultados/3_cinza.jpg", cinza)

# 4. Sobel
sobel_x = cv2.Sobel(cinza, cv2.CV_64F, 1, 0, ksize=3)
sobel_y = cv2.Sobel(cinza, cv2.CV_64F, 0, 1, ksize=3)

sobel_x_abs = cv2.convertScaleAbs(sobel_x)
sobel_y_abs = cv2.convertScaleAbs(sobel_y)
sobel = cv2.addWeighted(sobel_x_abs, 0.5, sobel_y_abs, 0.5, 0)

cv2.imwrite("resultados/4_sobel.jpg", sobel)

# 5. Diferença absoluta
diferenca = cv2.absdiff(cinza, sobel)
cv2.imwrite("resultados/5_diferenca.jpg", diferenca)

# 6. Máscara binária
_, mascara = cv2.threshold(diferenca, 25, 255, cv2.THRESH_BINARY)
cv2.imwrite("resultados/6_mascara.jpg", mascara)

# 7. Dilatação
kernel = np.ones((3, 3), np.uint8)
dilatada = cv2.dilate(mascara, kernel, iterations=1)
cv2.imwrite("resultados/7_dilatacao.jpg", dilatada)

# 8. Resultado final
contornos, _ = cv2.findContours(dilatada, cv2.RETR_LIST, cv2.CHAIN_APPROX_SIMPLE)

resultado = imagem.copy()
quantidade = 0

for contorno in contornos:
    area = cv2.contourArea(contorno)

    # Ignora regiões pequenas demais e grandes demais
    if area > 50 and area < 5000:
        cv2.drawContours(resultado, [contorno], -1, (0, 0, 255), 2)
        quantidade += 1

cv2.imwrite("resultados/8_resultado_final.jpg", resultado)

print(f"Processamento concluído. Regiões detectadas: {quantidade}")