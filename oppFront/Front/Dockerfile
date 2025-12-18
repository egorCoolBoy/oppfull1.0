# Используем лёгкий Node образ с http-server
FROM node:20-alpine
WORKDIR /app

# Копируем все файлы фронта
COPY . .

# Устанавливаем простой сервер для отдачи статики
RUN npm install -g http-server

# Экспонируем порт, например 8080
EXPOSE 8080

# Запуск сервера
CMD ["http-server", "-p", "8080", "-a", "0.0.0.0"]
