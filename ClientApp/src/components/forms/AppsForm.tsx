"use client";

import { forwardRef, useImperativeHandle } from "react";
import { Controller, useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { appsSchema, type AppInput } from "@/schemas/appsSchema";
import { Switch } from "../ui/switch";

interface AppsFormProps {
  defaultValues?: Partial<AppInput>;
  mode?: "add" | "edit";
  onSubmit: (data: AppInput) => void | Promise<void>;
}

export interface AppsFormRef {
  submit: () => void;
}

const AppsForm = forwardRef<AppsFormRef, AppsFormProps>(
  ({ defaultValues = {}, onSubmit }, ref) => {
    const fullDefaultValues: AppInput = {
      name: defaultValues?.name ?? "",
      description: defaultValues?.description ?? "",
      recordStatus:
        typeof defaultValues?.recordStatus === "boolean"
          ? defaultValues.recordStatus
          : false,
    };

    const {
      register,
      handleSubmit,
      formState: { errors },
      control,
    } = useForm<AppInput>({
      resolver: zodResolver(appsSchema),
      defaultValues: fullDefaultValues,
    });

    // Expose submit to parent
    useImperativeHandle(ref, () => ({
      submit: () => handleSubmit(onSubmit)(),
    }));

    return (
      <form className="flex flex-col gap-y-4">
        {/* Name */}
        <div className="form-input-group">
          <label className="form-label">Name</label>
          <input {...register("name")} className="form-input" />
          {errors.name && <p className="error-msg">{errors.name.message}</p>}
        </div>

        {/* Description */}
        <div className="form-input-group">
          <label className="form-label">Description</label>
          <textarea
            {...register("description")}
            className="form-input resize-none"
            rows={4}
          />
          {errors.description && (
            <p className="error-msg">{errors.description.message}</p>
          )}
        </div>

        {/* Record status */}
        <div>
          <Controller
            name="recordStatus"
            control={control}
            render={({ field }) => (
              <div className="flex items-center space-x-2">
                <Switch
                  checked={field.value as boolean}
                  onCheckedChange={field.onChange}
                  id="recordStatus"
                />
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
  }
);

AppsForm.displayName = "AppsForm";
export default AppsForm;
