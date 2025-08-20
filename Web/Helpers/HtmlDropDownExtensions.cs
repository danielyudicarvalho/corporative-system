// /*************************************************************
//  *e-Crea
//  *************************************************************
//  *
//  * 
//  * 
//  * All rights reserved ©.	
//  * 
//  * Criado por: João
// *  Data da criação: 
//  * Modificado por: 
//  * Data da modificação: 
//  * Observação: 
//  * ***********************************************************
// */

namespace MVC.Helpers
{
    using Commons.Util;
    using System;
    using System.ComponentModel;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;

    public static class HtmlDropDownExtensions
    {
        public static MvcHtmlString EnumDropDownListFor<TModel, TProperty, TEnum>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TProperty>> expressionID, Expression<Func<TModel, TEnum>> expression)
        {
            return EnumDropDownListFor(htmlHelper, expressionID, expression, null, null, true);
        }

        public static MvcHtmlString EnumDropDownListFor<TModel, TProperty, TEnum>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TProperty>> expressionID, Expression<Func<TModel, TEnum>> expression, bool order)
        {
            return EnumDropDownListFor(htmlHelper, expressionID, expression, null, null, order);
        }

        public static MvcHtmlString EnumDropDownListFor<TModel, TProperty, TEnum>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TProperty>> expressionID, Expression<Func<TModel, TEnum>> expression, string optionLabel)
        {
            return EnumDropDownListFor(htmlHelper, expressionID, expression, optionLabel, null, true);
        }

        public static MvcHtmlString EnumDropDownListFor<TModel, TProperty, TEnum>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TProperty>> expressionID, Expression<Func<TModel, TEnum>> expression, string optionLabel, bool order)
        {
            return EnumDropDownListFor(htmlHelper, expressionID, expression, optionLabel, null, order);
        }

        public static MvcHtmlString EnumDropDownListFor<TModel, TProperty, TEnum>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TProperty>> expressionID, Expression<Func<TModel, TEnum>> expression, object htmlAttributes)
        {
            return EnumDropDownListFor(htmlHelper, expressionID, expression, null, htmlAttributes, true);
        }

        public static MvcHtmlString EnumDropDownListFor<TModel, TProperty, TEnum>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TProperty>> expressionID, Expression<Func<TModel, TEnum>> expression, object htmlAttributes, bool order)
        {
            return EnumDropDownListFor(htmlHelper, expressionID, expression, null, htmlAttributes, order);
        }

        public static MvcHtmlString EnumDropDownListFor<TModel, TProperty, TEnum>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TProperty>> expressionID, Expression<Func<TModel, TEnum>> expression, string optionLabel, object htmlAttributes)
        {
            return EnumDropDownListFor(htmlHelper, expressionID, expression, optionLabel, htmlAttributes, true);
        }

        public static MvcHtmlString EnumDropDownListFor<TModel, TProperty, TEnum>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TProperty>> expressionID, Expression<Func<TModel, TEnum>> expression, string optionLabel, object htmlAttributes, bool order)
        {
            var metadata = ModelMetadata.FromLambdaExpression(expression, htmlHelper.ViewData);
            var enumType = GetNonNullableModelType(metadata);
            var values = Enum.GetValues(enumType).Cast<TEnum>();
            var converter = TypeDescriptor.GetConverter(enumType);
            var items = from value in values select new SelectListItem
            {
                Text = Funcoes.FormatarNomeEnum(converter.ConvertToString(value)),
                Value = Convert.ToInt32(value).ToString(),
                Selected = value.Equals(metadata.Model)
            };

            return htmlHelper.DropDownListFor(expressionID, order ? items.OrderBy(x => x.Text) : items, optionLabel, htmlAttributes);
        }

        private static Type GetNonNullableModelType(ModelMetadata modelMetadata)
        {
            var realModelType = modelMetadata.ModelType;
            var underlyingType = Nullable.GetUnderlyingType(realModelType);
            if (underlyingType != null)
            {
                realModelType = underlyingType;
            }

            return realModelType;
        }
    }
}