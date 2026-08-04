/* eslint-disable jsx-a11y/no-static-element-interactions */
import React from "react";
import { connect } from "react-redux";
import { systemActions } from "../../../redux/actions";

const FilterBanner = (props) => (
  <blockquote className="blockquote blockquote-mb">
    {props.filterExpression !== "" ? (
      <p className="mb-0 filter d-inline">
        <span style={{ color: "black" }}>Showing Results for: </span>
        {props.filterExpression}
        {
          // eslint-disable-next-line jsx-a11y/no-static-element-interactions
          // eslint-disable-next-line jsx-a11y/click-events-have-key-events
          <span
            className="ml-2 text-danger"
            onClick={() => {
              props.toggleEverythingSelected(false);
              props.allRowsCheckBoxToggler(false);
              props.clearFilterBanner(true);
              props.setFilterBanner("");
            }}
          >
            <i className="fas fa-times-circle" />
          </span>
        }
      </p>
    ) : (
      ""
    )}
  </blockquote>
);

const mapStateToProps = (state) => ({
  filterExpression: state.system.filterExpression,
  allRowsCheckBoxToggler: state.system.allRowsToggler,
});

const mapDispatchToProps = (dispatch) => ({
  setFilterBanner: (data) => dispatch(systemActions.setFilterBanner(data)),
  clearFilterBanner: (data) => dispatch(systemActions.clearFilterBanner(data)),
  toggleEverythingSelected: (flag) =>
    dispatch(systemActions.toggleEverythingSelected(flag)),
});

export default connect(mapStateToProps, mapDispatchToProps)(FilterBanner);
