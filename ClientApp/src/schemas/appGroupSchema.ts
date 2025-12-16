import { z } from "zod";

export const appGroupSchema = z.object({
  name: z.string().min(2, "Name is required"),
  description: z.string().min(5, "Description must be at least 5 characters"),
  appId: z.number(),
  recordStatus: z.preprocess(
    (val) => (val === "" || val == null ? false : Boolean(val)),
    z.boolean()
  ),
});

export type AppGroupData = z.infer<typeof appGroupSchema>;
export type AppGroupInput = z.input<typeof appGroupSchema>;
