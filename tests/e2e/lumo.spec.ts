import { expect, test } from "@playwright/test";

test("search and open a photographer", async ({ page }) => {
  await page.goto("/");
  await page.getByLabel("City").fill("Turku");
  await page.getByRole("button", { name: "Search" }).click();
  await expect(page).toHaveURL(/city=Turku/);
  await expect(page.getByRole("heading", { name: "Aino Lehto" })).toBeVisible();
  await page.getByRole("link", { name: "Aino Lehto" }).first().click();
  await expect(page.getByRole("heading", { name: "Aino Lehto", exact: true })).toBeVisible();
});

test("customer can sign in", async ({ page }) => {
  await page.goto("/login");
  await page.getByRole("button", { name: "Sign in" }).click();
  await expect(page).toHaveURL(/account/);
  await expect(page.getByRole("heading", { name: "Demo Customer" })).toBeVisible();
});

test("booking page calculates transparent total", async ({ page }) => {
  await page.goto("/photographers/aino-lehto");
  await page.getByRole("link", { name: "Book this package" }).first().click();
  await page.getByLabel("Travel distance from photographer, km").fill("50");
  await expect(page.getByText("VAT")).toBeVisible();
  await expect(page.getByText("Deposit due now")).toBeVisible();
});

