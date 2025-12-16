import { z } from "zod";

export const appsSchema = z.object({
  name: z.string().min(2, "Name is required"),
  description: z.string().min(5, "Description must be at least 5 characters"),
  recordStatus: z.preprocess(
    (val) => (val === "" || val == null ? false : Boolean(val)),
    z.boolean()
  ),
});

export type AppData = z.infer<typeof appsSchema>;
export type AppInput = z.input<typeof appsSchema>;
