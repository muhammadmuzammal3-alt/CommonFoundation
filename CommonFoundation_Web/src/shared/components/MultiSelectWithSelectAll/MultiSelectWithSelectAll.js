import React, { useRef } from "react";
import ReactSelect from "react-select";
import {
  removeValidationProperty,
  addInvalidationProperty,
} from "../../searchableDropdownValidation";
import { getCustomStyle } from "./getCustomStyle";

const MultiSelectWithSelectAll = (props) => {
  const valueRef = useRef(props.value);
  valueRef.current = props.value;

  const selectAllOption = {
    id: "-1",
    name: "Select All",
  };

  const isSelectAllSelected = () =>
    valueRef.current.length === props.options.length ||
    valueRef.current.some(({ id }) => id === "-1");

  const isOptionSelected = (option) =>
    valueRef.current.some(({ id }) => id === option.id) ||
    isSelectAllSelected();

  const getOptions = () => [selectAllOption, ...props.options];

  const getValue = () =>
    isSelectAllSelected() ? [selectAllOption] : props.value;

  const onChange = (newValue, actionMeta) => {
    const { action, option, removedValue } = actionMeta;

    if (action === "select-option" && option.id === selectAllOption.id) {
      props.onChange(props.options, actionMeta);
    } else if (
      (action === "deselect-option" && option.id === selectAllOption.id) ||
      (action === "remove-value" && removedValue.id === selectAllOption.id)
    ) {
      props.onChange([], actionMeta);
    } else if (
      actionMeta.action === "deselect-option" &&
      isSelectAllSelected()
    ) {
      props.onChange(
        props.options.filter(({ id }) => id !== option.id),
        actionMeta
      );
    } else {
      props.onChange(newValue || [], actionMeta);
    }
  };

  return (
    <>
      {props.isRequired ? <span className="required-class"> *</span> : ""}
      <ReactSelect
        isMulti
        styles={getCustomStyle(props.zIndexValue)}
        isOptionSelected={isOptionSelected}
        options={getOptions()}
        value={getValue()}
        onChange={onChange}
        hideSelectedOptions={false}
        closeMenuOnSelect={false}
        getOptionLabel={(x) => x.name}
        getOptionValue={(x) => x.id}
        menuPortalTarget={document.body}
        isClearable={props.isRequired ? false : true}
        onMenuOpen={() =>
          props.isRequired ? removeValidationProperty(getValue(), 0) : null
        }
        onBlur={() =>
          props.isRequired
            ? addInvalidationProperty(getValue(), props.index)
            : null
        }
      />
    </>
  );
};
export default MultiSelectWithSelectAll;
