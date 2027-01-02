import { ApiError, sendFile } from './client'

// The same limit is in ImageFolder.cs.
const MAX_IMAGE_SIZE = 20 * 1024 * 1024

export const IMAGE_TYPES = 'image/png,image/jpeg,image/webp'

export const imageRefusals: Record<string, string> = {
  ImageIsWrong: 'Изображение не подошло. Нужен файл PNG, JPEG или WebP.',
  ImageIsTooBig: 'Изображение больше 20 МБ. Выберите файл поменьше.',
}

export function checkImageSize(image: File) {
  if (image.size > MAX_IMAGE_SIZE) throw new ApiError('The image is too big', 413, 'ImageIsTooBig')
}

export async function sendImage(url: string, image: File): Promise<void> {
  checkImageSize(image)
  await sendFile(url, 'image', image)
}
