import React from "react";
import NumberFormat from "react-number-format";
import { NumberFormatFieldValidation } from "./NumberFormatFieldValidation";
import { getItemFromStorage } from "../../../system";

const NumberFormatField = (props) => {
  const { value, setValue, requiredId } = props;

  let thousandSeparator = getItemFromStorage("thousandSeparator") || ",";
  let decimalSeparator = getItemFromStorage("decimalSeparator") || ".";

  const onChangeHandler = (event)=>{
    let { floatValue} = event;
    if (floatValue) setValue(floatValue)
    else setValue(null)
  }
  return (
    <>
      <NumberFormat
        id={requiredId}
        value={value}
        displayType="input"
        thousandSeparator={thousandSeparator}
        decimalSeparator={decimalSeparator}
        onValueChange={onChangeHandler}
        className="input-height"
        onBlur={() => NumberFormatFieldValidation(value, requiredId)}
      />
    </>
  );
};
export default NumberFormatField;
