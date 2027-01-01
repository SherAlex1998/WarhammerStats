import { useState, type FormEvent } from 'react'
import { checkImageSize, IMAGE_TYPES } from '../api/images'
import { addNewsPost, changeNewsImage, describeNewsRefusal, removeNewsImage, updateNewsPost } from '../api/news'
import type { NewsPost } from '../api/types'
import { Dialog } from '../components/Dialog'
import { Field } from '../components/Field'

type NewsEditorProps = {
  // Null for a new post.
  post: NewsPost | null
  onClose: () => void
}

export function NewsEditor({ post, onClose }: NewsEditorProps) {
  const [savedId, setSavedId] = useState(post?.id ?? null)
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)

  // The text is saved before the picture. If the picture fails, the next try must not publish the post again.
  async function save(title: string, text: string): Promise<number> {
    if (savedId !== null) {
      await updateNewsPost(savedId, { title, text })
      return savedId
    }
    const { id } = await addNewsPost({ title, text })
    setSavedId(id)
    return id
  }

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const image = form.get('image') as File

    setError('')
    setIsSaving(true)
    try {
      checkImageSize(image)
      const id = await save(String(form.get('title')).trim(), String(form.get('text')).trim())
      if (image.size > 0) await changeNewsImage(id, image)
      else if (form.has('removesImage')) await removeNewsImage(id)
      onClose()
    } catch (error) {
      setError(describeNewsRefusal(error))
      setIsSaving(false)
    }
  }

  return (
    <Dialog title={post ? 'Изменить новость' : 'Новая новость'} subtitle="Появится на главной странице" onClose={onClose}>
      <form onSubmit={submit} className="grid gap-5 p-5 sm:p-6">
        <Field label="Заголовок" id="title" isRequired>
          <input id="title" name="title" defaultValue={post?.title} required pattern=".*\S.*" maxLength={100} autoComplete="off" className="field" />
        </Field>
        <Field label="Текст" id="text" isRequired>
          <textarea id="text" name="text" defaultValue={post?.text} required rows={8} maxLength={5000} className="field py-2" />
        </Field>
        {post?.imageUrl && (
          <div>
            <img src={post.imageUrl} alt="Изображение новости" className="aspect-3/2 w-full max-w-60 object-cover" />
            <label className="mt-2 flex min-h-11 items-center gap-3">
              <input type="checkbox" name="removesImage" className="size-5 shrink-0 accent-accent" />
              Убрать изображение
            </label>
          </div>
        )}
        <Field label={post?.imageUrl ? 'Заменить изображение' : 'Изображение'} id="image">
          <input id="image" name="image" type="file" accept={IMAGE_TYPES} className="field py-2 text-muted file:mr-3 file:font-medium file:text-ink" />
        </Field>

        <p role="alert" className="text-accent empty:hidden">
          {error}
        </p>

        <button type="submit" disabled={isSaving} className="button-primary">
          {post ? 'Сохранить' : 'Опубликовать'}
        </button>
      </form>
    </Dialog>
  )
}
