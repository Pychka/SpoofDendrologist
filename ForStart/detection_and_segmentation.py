import os
import cv2
import json
from datetime import datetime
import numpy as np
from ultralytics import YOLO


def predict(model_path, image_path):
    # Проверяем существуют ли файлы
    if not (os.path.exists(model_path) & os.path.exists(image_path)):
        return None
        
    # Загружаем модель
    model = YOLO(model_path)
    
    # Производим детекцию и сегментацию
    results = model.predict(image_path)
    
    # Возвращаем результат
    return results[0]


def create_json(output_dir, boxes, polygons, masks):
    try:
        # Формируем список объектов
        objects = []
        object_num = 1
        for object_data in zip(boxes, polygons, masks):
            bbox, polygon, mask = object_data
            polygon = polygon.tolist()
            
            objects.append(
                {
                    "ObjectName": f"object_{object_num}",
                    "BBox": bbox,
                    "Polygon": polygon,
                }
            )
            object_num += 1

        # Сохраняем список в json
        with open(os.path.join(output_dir, "objects.json"), "w", encoding="utf-8") as file:
            json.dump(objects, file, ensure_ascii=False)
        
        return True
            
    except Exception as e:
        return False
    

def create_image(image_path, output_dir, boxes, polygons):
    if not os.path.exists(image_path):
        return False
    
    # Загружаем изображение
    img = cv2.imread(image_path)

    # Масштабируем
    img_size = max(img.shape[0], img.shape[1])
    size = 2000
    scale = size/img_size
    img_resized = cv2.resize(img, (0, 0), fx=scale, fy=scale)

    object_num = 1
    for object_data in zip(boxes, polygons):
        bbox, polygon = object_data
        polygon = np.array(polygon.tolist(), dtype=np.int32)
        
        
        bbox = [int(coord * scale) for coord in bbox]
        polygon = (polygon * scale).astype(np.int32)
        
        # Рамка
        x1, y1, x2, y2 = bbox
        cv2.rectangle(img_resized, (x1, y1), (x2, y2), (0, 255, 0), 2)
        
        # Полигон
        polygon_points = polygon.reshape((-1, 1, 2))
        overlay = img_resized.copy()
        cv2.fillPoly(overlay, [polygon_points], color=(0, 0, 255))
        img_with_poly = cv2.addWeighted(overlay, 0.4, img_resized, 0.6, 0)
        cv2.polylines(img_with_poly, [polygon_points], True, (0, 0, 255), 2)
        
        # === Добавляем текст в нижний левый угол рамки ===
        label = f"object_{object_num}"
        font = cv2.FONT_HERSHEY_SIMPLEX
        font_scale = 2
        thickness = 5

        # Координаты текста (нижний левый угол рамки, немного выше края)
        text_x, text_y = x1, y2 - 5  

        # Сначала обводка (чёрная, потолще)
        cv2.putText(img_with_poly, label, (text_x, text_y), font, font_scale, (0, 0, 0), thickness + 10, cv2.LINE_AA)

        # Потом сам текст (белый)
        cv2.putText(img_with_poly, label, (text_x, text_y), font, font_scale, (255, 255, 255), thickness, cv2.LINE_AA)

    # Сохраняем результат
    cv2.imwrite(os.path.join(output_dir, "image.jpg"), img_with_poly)
    
    return True


def cut_objects(image_path, output_dir, boxes, masks):
    if not os.path.exists(image_path):
        return False
    
    try:
        # Создаём папку для выходных изображений вырезанных объектов
        result_dir = os.path.join(output_dir, "cut_objects")
        os.makedirs(result_dir, exist_ok=True)

        # Читаем изображение
        img = cv2.imread(image_path)
        h, w, _ = img.shape
        
        object_num = 1
        for object_data in zip(boxes, masks):
            bbox, mask = object_data
            
            # Берём маску
            mask = np.array(mask, dtype=np.float32) # в numpy
            mask = cv2.resize(mask, (w, h))
            mask = (mask * 255).astype(np.uint8)    # переводим в 0/255

            # Применяем маску
            obj_only = cv2.bitwise_and(img, img, mask=mask)

            # Вырезаем только область объекта по bbox
            x1, y1, x2, y2 = map(int, bbox)
            cropped = obj_only[y1:y2, x1:x2]

            # Сохраняем результат
            cv2.imwrite(os.path.join(result_dir, f"object_{object_num}.jpg"), cropped)
            
            object_num += 1
        
        return True
    
    except Exception as e:
        return False


def perform_detection(model_path, image_path, output_dir):
    time_stamp = datetime.now().strftime("day%d_%m_%Y_time%H_%M_%S")
    result_dir = os.path.join(output_dir, f"detection_{time_stamp}")
    os.makedirs(result_dir, exist_ok=True)
    
    model_result = predict(model_path, image_path)
    if model_result is None:
        return False, ""
    
    boxes = model_result.boxes.xyxy.tolist()
    if len(boxes) == 0:
        os.rmdir(result_dir)
        return False, ""
    polygons = model_result.masks.xy
    masks = model_result.masks.data.tolist()
    
    if not create_image(image_path, result_dir, boxes, polygons):
        return False, ""
    
    if not create_json(result_dir, boxes, polygons, masks):
        return False, ""
    
    if not cut_objects(image_path, result_dir, boxes, masks):
        return False, ""
    
    return True, result_dir