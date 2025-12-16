"use client";

import { forwardRef, useImperativeHandle } from "react";
import { useForm, Controller } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import ReactQuill from "react-quill-new";
import "react-quill-new/dist/quill.snow.css";

import { Switch } from "@/components/ui/switch";
import { z } from "zod";
import { emailTemplateSchema, type EmailTemplateData } from "@/schemas/emailTemplateSchema";
import { CustomSelect } from "../common/Select";

interface EmailTemplateFormProps {
  mode?: "add" | "edit";
  defaultValues?: Partial<z.input<typeof emailTemplateSchema>>;
  onSubmit: (data: EmailTemplateData) => void | Promise<void>;
}
export interface EmailTemplateFormRef {
  submit: () => void;
}

const EmailTemplateForm = forwardRef<
  EmailTemplateFormRef,
  EmailTemplateFormProps
>(({ defaultValues, onSubmit }, ref) => {
  const {
    control,
    register,
    handleSubmit,
    trigger,
    formState: { errors },
  } = useForm<z.input<typeof emailTemplateSchema>>({
    resolver: zodResolver(emailTemplateSchema),
    defaultValues: {
      type: "",
      subject: "",
      body: "",
      recordStatus: false,
      ...defaultValues,
    },
  });


  useImperativeHandle(ref, () => ({
  submit: async () => {
    // Trigger validation
    const isValid = await trigger();
    if (!isValid) return false;

    // Handle submit
    await handleSubmit(async (data) => {
      const validatedData = emailTemplateSchema.parse(data);
      await onSubmit(validatedData);
    })();

    return true;
  },
}));


  const modules = {
    toolbar: [
      [{ font: [] }, { size: [] }],
      ["bold", "italic", "underline", "strike"],
      [{ color: [] }, { background: [] }],
      [{ script: "sub" }, { script: "super" }],
      [{ list: "ordered" }, { list: "bullet" }],
      [{ align: [] }],
      ["blockquote", "code-block"],
      ["link", "video"],
      [{ table: [] }],
      ["clean"],
    ],
    table: true,
  };

  const emailTemplateType = [
    { id: 1, name: "Invitation" },
    { id: 2, name: "Reset Password" },
  ];

  return (
    <form className="flex flex-col gap-y-6">
      {/* Type (CustomSelect) */}
      <div className="form-input-group">
        <Controller
          name="type"
          control={control}
          render={({ field }) => (
            <CustomSelect
              label="Type"
              placeholder="Select Type"
              options={emailTemplateType.map((et) => ({
                value: et.id,
                label: et.name,
              }))}
              value={field.value as number | undefined}
              onChange={(val) => field.onChange(Number(val))}
            />
          )}
        />
        {errors.type && <p className="error-msg">{errors.type.message}</p>}
      </div>

      {/* Subject */}
      <div className="form-input-group">
        <label className="form-label">Subject</label>
        <input {...register("subject")} className="form-input" />
        {errors.subject && (
          <p className="error-msg">{errors.subject.message}</p>
        )}
      </div>

      {/* Body (ReactQuill) */}
      <div className="form-input-group">
        <label className="form-label">Body</label>
        <Controller
          name="body"
          control={control}
          render={({ field }) => (
            <ReactQuill
              value={field.value as string | undefined}
              onChange={field.onChange}
              modules={modules}
              theme="snow"
            />
          )}
        />
        {errors.body && <p className="error-msg">{errors.body.message}</p>}
      </div>

      {/* Record Status (Switch) */}
      <div>
        <Controller
          name="recordStatus"
          control={control}
          render={({ field }) => (
            <div className="flex items-center space-x-2">
              <Switch
                checked={field.value as boolean | undefined}
                onCheckedChange={field.onChange}
                id="recordStatus"
              />
              {/* <label */}
              <label
                htmlFor="recordStatus"
                className="text-sm font-medium text-white leading-none peer-disabled:cursor-not-allowed peer-disabled:opacity-70"
              >
                {field.value ? "Active" : "Inactive"}
              </label>
            </div>
          )}
        />
      </div>
    </form>
  );
});
EmailTemplateForm.displayName = "EmailTemplateForm";
export default EmailTemplateForm;
